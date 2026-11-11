# 可过关验证 · 2026-11-07

用户已授权按真实能力和事件门禁逐关实际试玩、修复并复测。本批尚未取得实际输入通关证据；不可将已保存、静态匹配或启动请求等同于实测通过。

## 当前结果

- 活动模板Skill guard通过，FrameworkScene干净，未重放整房位移。
- 新增WindwardPassabilityProbe：隔离正式试玩、真实按键、每段最多5秒自动暂停，记录位置、能力、事件、死亡恢复。无运行时坐标/能力/事件写入。
- MCP主动请求刷新编译，新类型已加载，Editor程序集MVID ec27f2cf-5766-4165-8ce3-53d114121a6b；非编译/更新，Console错误0。
- FirstStep正式Profile邻接预设已创建，authoringReview=false，不种事件。第一次启动因BrokenRoad Left/2到达身体与CompositeCollider2D重叠而被拦，未进入Play。
- 已定位原地形阶梯侧面接触半径问题；只将Left/2到达点[14,-8.59]改为[13.75,-8.59]。地形/机关/恢复点不动。已保存并MCP资源刷新，备份及证据见fixes。
- 第二次正式启动请求已发出，MCP超时；按30秒间隔重连10次均失败，已停止依赖MCP的操作。请求结果和当前Play状态未知，只有request.json，无ready/frame/command证据。已请用户检查阻塞弹窗；接续必须先查原请求结果，禁止重发Start或整房位移。

## 范围与判定

森林19房真实Profile：FirstStep/BrokenRoad为F，JumpMushroom通过forest.unlock.wall-tech.v1事件进入FW，后续普通房FW。序章4房、山顶10房保留历史LegacyDiagnostic装配并单独记录，不宣称正式能力资格。

逐关核对入口至出口、上下行/回落、机关/危险/隐藏墙、死亡恢复、加载、旗标交互及事件门禁；随后30条跨房接缝与正式起点章节路线。旧F02及旧固定坐标自动路线不启动。

## 逐房记录

| 房间 | 状态 | 能力口径 |
|---|---|---|
| PrologueA | pending | LegacyDiagnostic original loadout; no formal Profile qualification |
| PrologueB | pending | LegacyDiagnostic original loadout; no formal Profile qualification |
| PrologueC | pending | LegacyDiagnostic original loadout; no formal Profile qualification |
| PrologueD | pending | LegacyDiagnostic original loadout; no formal Profile qualification |
| FirstStep | formal-start-requested-MCP-unresponsive | Profile + real event |
| BrokenRoad | arrival-fixed-awaiting-runtime | Profile + real event |
| JumpMushroom | pending | Profile + real event |
| MushroomForest | pending | Profile + real event |
| StandOnMantis | pending | Profile + real event |
| BounceOtherWay | pending | Profile + real event |
| StickerBehind | pending | Profile + real event |
| FlyingMantis | pending | Profile + real event |
| LonelySticker | pending | Profile + real event |
| DandelionBounce | pending | Profile + real event |
| Rest | pending | Profile + real event |
| Crossroad | pending | Profile + real event |
| BetweenWallDandelion | pending | Profile + real event |
| PlatformlessJump | pending | Profile + real event |
| WindAboveMantis | pending | Profile + real event |
| EndOfForest | pending | Profile + real event |
| TravelWithMantis | pending | Profile + real event |
| FallingMantis | pending | Profile + real event |
| MoveWithCloud | pending | LegacyDiagnostic original loadout; no formal Profile qualification |
| WallAndJump | pending | LegacyDiagnostic original loadout; no formal Profile qualification |
| FromWallToCloud | pending | LegacyDiagnostic original loadout; no formal Profile qualification |
| TwoCloud | pending | LegacyDiagnostic original loadout; no formal Profile qualification |
| FollowCloud | pending | LegacyDiagnostic original loadout; no formal Profile qualification |
| JumpToOtherSide | pending | LegacyDiagnostic original loadout; no formal Profile qualification |
| FollowCloudToOtherSide | pending | LegacyDiagnostic original loadout; no formal Profile qualification |
| NearTop | pending | LegacyDiagnostic original loadout; no formal Profile qualification |
| VeryClose | pending | LegacyDiagnostic original loadout; no formal Profile qualification |
| Top | pending | LegacyDiagnostic original loadout; no formal Profile qualification |
| FallingMantisApproach | pending | Profile + real event |

身份、文件哈希、采用后差异见[room-results.json](room-results.json)。历史采用和线上发布证据不覆盖。

## 停止点与接续

连接恢复前不能完成保存重开复核、实际输入、运行制作回执或后续逐关通关结论。新Editor工具编译已在断连前实际验证，不存在待编译修改。当前33房实机通关通过数为0（未完成，不代表33房失败）。BrokenRoad的局部到达点修复尚未同步到线上；上一阶段已发布版本保持其历史快照，不将本轮未验证修复标成已发布。详见[连接停止回执](connection-stop.json)、[编译证据](compile-validation.json)、[首次正式入口失败](forest-start-01/result.json)。

## MCP恢复后的实测

已确认旧会话停止、玩家0、无清理残留。BrokenRoad到达点保存重开检查Safe=true，有支撑，无实体/危险重叠。forest-start-04已正式进入Play，独立存储，唯一玩家。真实D输入从FirstStep跨入BrokenRoad，crossings=1，生命100，无死亡，事件空，实际能力仅windward/flag-wave，检查点与一跳邻接加载切换正常。继续以D+Space跳上BrokenRoad阶梯，尚未完成全关。运行出现贴纸拾取身份/原位置/触发器配置错误，待定位修复。当前会话采用分段自动暂停，证据见forest-start-04/frames.jsonl。

## 贴纸配置修复与复测

定位为已移动拾取对象仍引用旧固定位置目录。原Content.asset未修改；新建AdoptedStickerCatalog.asset，保留13定义、11身份、来源及固定位置校验，按当前已保存场景更新11点坐标，10个内容场景重新绑定。备份与逐点回执见fixes/sticker-catalog-rebind.json。forest-start-05重新正式进入：BrokenRoad的forest-sticker-4与JumpMushroom的forest-sticker-10均Ready=true、LastError=null，Console错误0。真实D再次跨房，F能力、事件空、唯一玩家正确。平台路线3次坠落后均成功恢复同一检查点，生命100和挥旗1次恢复；尚未完成BrokenRoad。发现短输入段基于EditorApplication.update存在时长偏差，现将工具驱动改为正式PlayerLoop逐帧驱动，已主动请求MCP编译，待新程序集确认后复测。未据失败操作改动地形或授予能力。

逐帧工具编译已完成：Editor程序集MVID 584fe2af-2824-4b58-bf33-1faca430f7cb，FrameDriver已加载，非编译/更新，Console错误0。forest-start-06已正式进入并再次通过FirstStep→BrokenRoad。平台段仍在调试按键路线，出现坠落与恢复，不构成BrokenRoad通关证据；未修改地形、能力或事件。当前会话在分段结束后暂停，状态见forest-start-06/current-state.json。后续先等待正在进行的死亡恢复完成，再继续平台路线，不重复启动。

## 当前会话推进与路线缺口

未重复启动forest-start-06，完成死亡恢复并持续真实输入。已通过Left/2→原三段塌落平台→右侧安全地面。短输入采用实际暂停确认后再发下一段，不能仅凭墙钟等待；此前批次包含被拒绝/未执行的短段，均不计通过。当前F、空事件、玩家唯一。右侧至上层贴纸/左上顶口路线未完成；测量与两种修补方向见[BrokenRoad-review.md](BrokenRoad-review.md)，等待用户选择是否补齐关内踏板路线。没有改动地形或端口。当前暂停在右侧地面，captureFramerate已恢复原值，贴纸实际收集/保存、JumpMushroom事件仍待验证。

## 用户确认F路线修补

用户已确认保留房框端口、补F单向踏板。已停止并清理forest-start-06后保存4块宽3、厚0.2单向踏板：踏面(49.5,-3.5)、(49.25,0.5)、(36.5,3.5)、(17.5,8.5)。第二块因原岛体净空向右校准0.75。复用原木踏板Sprite，不移动原对象，不修改能力、端口、房框。保存重开核对4块Collider/Effector及踏面高度通过，MCP资源刷新、Console错误0。本轮无C#改动。已启动forest-start-07从FirstStep正式F起点复测，尚未判通关。备份和保存回执见fixes/BrokenRoad-before-F-route.unity.txt及BrokenRoad-F-route-saved.json。

forest-start-07实测：新增右侧两级与原贴纸平台通过，forest-sticker-4真实接触收集、Commits=1、LastSaveSucceeded=true、LastError=null，证据forest-start-07/sticker-collected.json。回接中段36.5踏板后向左跳受到原天花板截断，补第5块x32.5/top3.5同规格踏板，未改天花板；已保存并MCP资源刷新，Console错误0。现从FirstStep起点启动forest-start-08整段复测。贴纸保存重载与完整顶口跨房仍待完成。

## 已验证阶段结果：BrokenRoad主路线与JumpMushroom解锁

用户确认方案A已采用，最终5块踏板。forest-start-08从FirstStep起点F、事件空正式进入，经过BrokenRoad原三段塌落平台、新增两级右侧踏板、原贴纸平台、回接踏板、左侧原岛体/净空和最后上行踏板，真实Top/0跨入JumpMushroom。BrokenRoad整段零死亡、玩家唯一、生命100，未赋额外能力。仍有隐藏墙两态、所有下行/回落等附加项目待补，不称全部功能验收完成。

贴纸forest-sticker-4实际碰撞收集，Commits=1、LastSaveSucceeded=true、无错误。正式Save→Return→Continue后同一run，收集记录1条、背包物品1件，实际恢复Jump检查点，F/事件空保持。证据forest-start-08/sticker-reloaded.json；上一轮现场收集证据forest-start-07/sticker-collected.json。未手工写进度或读写正式存档。

JumpMushroom原蘑菇弹射、中柱跨越和右侧落脚已真实输入通过。失败尝试3次死亡均保留，恢复不提前解锁。未接触解锁物前实际向Right/2跳跃被__RuntimeAbilityGate_Right_2阻挡，事件空；随后返回实际触碰解锁物，forest.unlock.wall-tech.v1成功提交，allowed/owned由F变FW（wall-jump/wall-slide/flag-wave）。真实Right/2跨入MushroomForest成功，事件与FW保持，玩家唯一、生命100。证据JumpMushroom-gate-before.json、JumpMushroom-unlocked.json、JumpMushroom-exit.json。Jump本关高处贴纸、解锁后死亡/重载与返程白名单仍待补。

当前保留forest-start-08暂停会话，MushroomForest入口[57.061,15.390]，FW、事件已取得，ground=true。不要重复启动。captureFramerate已恢复0，Console错误0。本轮没有C#改动。后续继续同一会话验证MushroomForest及分支，完成附加项后停止并追加runtime制作回执，再同步网页最新修补；本轮5踏板尚未发布。

## MushroomForest运行推进

继续原forest-start-08，没有重复启动。真实FW和forest.unlock.wall-tech.v1保持。已通过入口挥旗→底部蘑菇(73.5,11.5)→右下(81.5,14.5)→中左(71.5,20.5)→中右(77.5,25.5)的弹射与挥旗衔接，途中激活新检查点。高台(76.5,35.5)仍未登顶，顶口与本关贴纸未完成。

右侧长墙接触时ContactWall=1、vy=-5，实际墙滑成立；真实按键墙跳发生。一次尝试坠入原底部危险区后，按新检查点恢复[65,14.41]并自然落到[65,10.39]，玩家唯一、生命100、FW和解锁事件保留。证据MushroomForest-recovery.json及frames.jsonl。后续重新完成中层蘑菇段，在侧壁尝试墙跳后未接上高台；未改地形、机关或能力。最后通过真实输入安全回到左下原地面，暂停位置见current-state.json；captureFramerate已恢复原值，Console错误0。后续继续当前会话，先解决高台段，不得将本关标记通过。

## 2026-11-08 MushroomForest主路线/右顶口/贴纸保存循环通过

继续原暂停会话forest-start-08，无重复启动，未修改场景、机关、速度或能力。实际完成上半区右侧贴纸平台、普通跳/挥旗/墙跳登上35.5高台、上层蘑菇/墙跳/转身挥旗登顶平台，真实Top/3跨入StandOnMantis并在[82.015,55.39]ground=true站稳，玩家唯一、生命100、挥旗恢复、FW和事件保留。首次顶口短暂跨房后回落的失败也保留，未把该次当稳定通行；后续补井道墙跳才稳定落脚。证据MushroomForest-upper-platform.json、MushroomForest-top-platform-stable.json、MushroomForest-Top3-stable.json。

forest-sticker-5真实收集Commits=1、LastSaveSucceeded=true、无错误。正式Save→Return→Continue同一run后，收集记录1、背包物品1；首个恢复采样在LateUpdate前Collected=false，推进0.6游戏秒后Ready=true/Collected=true/Commits=0，触发器关闭，无重新发放，见MushroomForest-sticker.json、MushroomForest-sticker-reloaded.json、MushroomForest-sticker-restored-ready.json。未改写进度。

Top/0左分支及该井双向通行尚未实测，部分上层危险区相对地形位置仍需补核对；不得把主路线Top/3通过写成全端口/全功能验收完成。StandOnMantis目前只有Bottom/3真实到达与稳定落脚证据，关内通行待继续。

为贴纸持久性验证执行正式继续后，当前会话按MushroomForest检查点恢复在右侧贴纸平台[91,29.390]，ground=true、生命100、FW及事件保持，暂停。不要重复启动。captureFramerate已恢复原值0，Console错误0。后续先继续Top/0分支或重新按真实路线进入StandOnMantis，随后逐关验证；所有尚未测试房间保持pending。临时目录延用20261107以保留同一证据链。

## 2026-11-08 左井双向及上层危险区修复

继续forest-start-08，Top/3再次稳定进入StandOnMantis，右井→下层通道→左井平台真实输入通过。从Bottom/0左侧2格下行缝自然回落到MushroomForest，随后以FW交替墙跳从y36.7爬回邻房并在[61.419,57.390]稳定站立。Top/0双向、长回落、隐藏墙真实接触Revealed=true/RevealCount=1/Alpha=0通过，生命100，无死亡，证据MushroomForest-Top0-down.json、MushroomForest-Top0-up-stable.json。注意down文件首次采样在触发前，后续frames及up文件记录真正揭示。

定位更正：WebOneWay_13/14位于x68/69，其视觉和碰撞实际一致，不是左井踏板，未移动它们。左井实际可持续下落并以FW墙跳爬升。Top/0声明到达点的独立支撑仍待另核，不以连续通行通过替代该检查。

上层危险区实际旧盒最高36.4、物理地面36.5，且原ci尖刺视觉有37.5/38.5高点，导致可站在部分可见尖刺上不受伤；回写前快照已存在同关系。本批按原17块ci Sprite物理轮廓新建Polygon触发并绑定原EntityContactTrap，原Box保留停用，StableId/Team/Interval/Payload不变，不改艺术、地形、端口或玩家参数。保存重开17路径和绑定通过，MCP刷新、Console错误0。备份与回执见fixes/MushroomForest-before-upper-hazard.unity.txt、MushroomForest-upper-hazard-saved.json。

修复前已用正式Save/Read及原CheckpointProgressCodec完整归档真实取得进度，1212字节、SHA见earned-before-hazard-fix.json；无手工能力/事件/坐标写入。已停止旧Play以保存修复，并为加载新场景启动forest-start-09，下一先经正式存储接口原样导入归档再Continue，核对字节/RunId/能力/事件与贴纸一致，然后实际触碰修复尖刺并验证恢复。尚未判定危险区运行修复通过。

危险区修复运行复测：forest-start-09已通过原CheckpointProgressCodec及正式SaveAsync/ContinueAsync原样恢复归档，编码字节相同，RunId保持e0eb80d3608d45d69eb8e62eebe3c535，未编辑能力/事件/坐标。真实行走、跳跃到修复尖刺后生命100→0、进入死亡，见forest-start-09/upper-hazard-contact.json。随后检查点恢复与FW/事件/两枚贴纸保留见upper-hazard-recovery.json。正常避险路线及后续逐关继续中。

## 2026-11-08 危险区复测及 StandOnMantis 连续通行

forest-start-09 原样恢复实际进度后，修复上层尖刺真实触碰死亡、检查点恢复均通过；正常避险路线再次穿过 MushroomForest 上层高台与 Top/3，生命100落稳StandOnMantis，见 hazard-fix-positive-route.json。Top/0双向、回落和隐藏墙结果见上节；独立声明到达点支撑仍单列待办。

StandOnMantis已按真实FW/事件完成Bottom/3→下层走廊→左井墙跳→左上检查点→塌落平台→安全挥旗站台→发风→岸边起跳登乘移动螳螂→载具起跳、空中转身挥旗→右岸→Right/1→BounceOtherWay Left/2。最终连续尝试从检查点到右岸和切关零死亡、健康100、玩家唯一，FW/事件保持。此前接车过头、低位直接挥旗等失败共4次真实危险死亡均保留，当前recoveries=5包含先前Mushroom危险复测1次；不将整轮写为零死亡。发风实测StrongBits=2、速度8，实际移动后HasRider=true；最终右岸(90.037,64.390)，下一房落稳(98.337,63.390)并激活原检查点。证据StandOnMantis-wind-driven-rider.json、StandOnMantis-right-bank.json、StandOnMantis-exit.json及frames.jsonl。没有修改螳螂、风、手感或地形。

诊断纠正：mantis-wind-gap.json采样时载具处于Returning、碰撞盒停用，bounds已退化，不能据此判断风检测缺陷；该文件仅保留失败诊断历史，不作为修复依据。实际教学方式为左安全站台发风后接车，已实测成立。螳螂两次登乘后离开会触发原返回，真实观察到返回原位；危险死亡后亦恢复。

BounceOtherWay入口到中部高台(116.945,68.390)已实际通过，尚未计整关通过。后半段/顶口继续中。全部未测试关卡仍pending。新运行修复尚未重新导出发布到妙搭，线上沿用旧批量基线。

## 2026-11-08 BounceOtherWay、StickerBehind、FlyingMantis 主路线

BounceOtherWay：Left/2入口→短阶→中央柱墙跳/转身挥旗→右木台→右侧方向蘑菇真实左弹→上方塌落平台→左上台地→Top/0墙跳。第一次跨顶口又回落，只计瞬态；补井道墙跳后StickerBehind内(105.985,87.390)ground=true，健康100、FW/事件/玩家唯一，新增死亡0。证据BounceOtherWay-center.json、BounceOtherWay-directional-mushroom.json、BounceOtherWay-Top0-stable.json；Top0.json为瞬态失败历史。底部危险、左蘑菇及全部返程仍未全覆盖。

StickerBehind：Bottom/0→两处短阶→第一刺坑跳/空中转身挥旗→柱侧FW调整→第一向上蘑菇真实弹射→第二柱墙跳/转身挥旗→第二向上蘑菇真实弹射→右侧长墙墙滑→下穿墙脚→右侧原检查点→Right/1→FlyingMantis入口(140.409,94.390)站稳，健康100。失败3次死亡记录保留，最终连续尝试从检查点到出口无死亡。证据StickerBehind-Right1.json和frames.jsonl。左侧forest-sticker-6未收集，保存/恢复验证未完成；不标全功能通过。

FlyingMantis：Left/0→高阶/塌落平台→左墙滑到小木台→木台左缘回落到下方安全岛→低处前进、避开悬刺。已实测底部向上蘑菇与右墙左向蘑菇的玩家弹射（FlyingMantis-bottom-right-mushrooms.json），单人弹回会落入中央危险区的失败保留。最终有效主路线为：安全岛先向右发风→短跳登乘移动螳螂（HasRider=true）→载具带玩家触发底部向上蘑菇（LaunchCount 5→6，载具/玩家竖直速度20，持续HasRider）→从载具正常起跳→右墙墙跳/转向挥旗→右岸→台阶→Right/0→DandelionBounce(182.969,95.890)站稳，健康100、FW/事件/唯一玩家。最终连续尝试从原检查点到出口无死亡；本关累计失败4次恢复，当前recoveries=12（包含此前各关）。未改载具/机关/风/手感/地形。证据FlyingMantis-wind.json、FlyingMantis-riding.json、FlyingMantis-carrier-mushroom-chain.json、FlyingMantis-right-ledge.json、FlyingMantis-Right0.json及frames。chain文件只证明本次承载中的底部蘑菇弹射，不据此声称两侧蘑菇连续承载全通过。Top/3→LonelySticker支线未测，仍待补。

当前保留forest-start-09原Play暂停，DandelionBounce入口站稳，尚未开始其完整通行。不要重复启动。全部未测试关卡保持pending。临时证据目录沿用20261107。Mushroom危险修复/旧BrokenRoad踏板等运行修补尚未重新导出发布，线上仍为旧批量基线。

## 2026-11-08 DandelionBounce风门禁与Rest顶口通行

DandelionBounce已通过Left/0→下伸墙脚→空中转向挥旗跨第一刺坑→第一小岛→第二朵蒲公英左分区真实弹回小岛→再次起跳/挥旗→第二花右分区弹射→高柱墙跳/挥旗→右侧花群/下伸墙脚→低地面发风令四花同时InWind=true、LaunchEnabled=false→实际穿过禁用花群并落地→离开探头范围、风到期四花InWind=false/LaunchEnabled=true/Occupied=false→木台与井道FW墙跳/最后挥旗→Top/4→Rest(221.999,105.390)稳定。健康100、FW/事件保持、唯一玩家。最终从检查点到稳定邻房连续尝试无死亡；此前本关4次死亡失败保留（recoveries12→16）。第一花中央向上弹射也有frames实际证据，首段最终采用FW空中挥旗跨越；不将最终路线写为六花逐一弹射全覆盖。

证据DandelionBounce-first-island.json、second-launch.json、four-flowers-disabled.json、flowers-restored.json、Top4-stable.json。wind-gate.json为首次高度过高未关闭，wind-gate-low.json仅顶部一花关闭，不以这两文件代替四花同时禁用证据。首次跨Top4后回落保留，最后补右壁最后墙跳与挥旗后真正落稳，Top4-stable已更新为真实ground=true终态。

Rest已真实通过Bottom/0→低阶梯→中部高台→右墙墙跳/挥旗回接上层→两组单向木台→Top/3进入Crossroad。顶口上方Crossroad支撑在左半口；误向右侧下行缝移动与仅普通跳高度不足的回落均保留，未计通过。最终在第二组木台(240.267,124.390)站稳后普通起跳+空中向右发风（角色向左回弹），落稳Crossroad(237.087,128.390)，ground=true、健康100、FW/事件/唯一玩家保持，Rest无新增死亡。证据Rest-Top3-stable.json（已覆盖先前瞬态记录）；Rest-Top3.json仅保留失败诊断，不计稳定通过。没有修改这些关卡地形、机关、物理或能力。原检查点在接近接口时可先激活，不能将检查点变更当切关或落脚通过。

当前forest-start-09同一Play暂停于Crossroad下层，尚未完成其关内路线/各分支，后续继续。captureFramerate暂为60仅测试节拍，fixedDeltaTime与手感参数未改，稳定交接前恢复原值0。未测分支与其余房间仍pending，运行修补未重新导出/发布。

## 2026-11-08 BetweenWallDandelion 支线、贴纸8与正式持久性

Crossroad最低Right/8→BetweenWallDandelion Left/2真实进入并在(258.085,128.390)落稳。该房只有一个正式接口，属于收集后返回的支线。最终主路线：入口→原方向蘑菇→第一组蒲公英左弹→右向发风令两花同时禁用→再次蘑菇弹射穿过花组→左侧低木台→FW墙跳/挥旗上中柱→柱右面低位发风→危险竹墙下穿与右向花弹射→右侧地面→弱风到期→右井交替墙跳/挥旗→右高木台(289.087,139.390)→横梁上方→左侧贴纸8。主路线失败2次真实死亡恢复保留（本次Continue前总recoveries16→18）；最终检查点至收集及返回连续尝试无死亡、健康100、真实FW/事件/唯一玩家保持。

第一、右侧两组蒲公英均有真实受风禁用证据；首次右侧过低发风虽然两花禁用但未赶上落脚面，随后死亡，不计通行通过。middle.json和middle-stable.json是早期未落稳诊断（ground=false），正式低木台站稳见frames，柱顶稳定见pillar-stable.json。right-floor.json采样仍在空中，真正右地面站稳见time282.498+ frames；upper-right-stable.json为高木台真正ground=true。不得因文件名将失败/瞬态计为通过。

forest-sticker-8实际Collected=true、Commits=1、LastSaveSucceeded=true、LastError=null，见BetweenWallDandelion-sticker.json。返回时左侧原塌落平台真实Hidden，角色穿过其缺口回落入口；随后Left/2→Crossroad Right/8并在(252.215,129.890)ground=true落稳，见return-collapse.json与return-Crossroad.json。未使用传送/进度写入完成路径。

正式Save→Return→Continue同一RunId e0eb80d3608d45d69eb8e62eebe3c535，贴纸记录1、背包物品1。推进0.6游戏秒后Collected=true、Commits=0、原触发器关闭，FW/事件和已收集4、5、8进度保留，无重复发放，见sticker-reloaded.json与sticker-restored-ready.json。Continue按本房实际原检查点恢复在(259.25,128.390)，该正式继续重建运行观察计数，recoveries/crossings从0重新计，不抹去此前18次恢复历史。随后继续实际返回Crossroad。

尚未测试的其他Crossroad接口与后续房间继续pending。本轮除先前Mushroom危险形状修复外，没有改本批新验证房间的场景、机关、地形或能力。线上尚未重新导出发布这些运行修补。

## 2026-11-08 连续输入验证方式与TravelWithMantis

补充测试方式核对：PlayerVerticalMotion在暂停/ClearVersion变化后会结束旧长按保持窗口；将一次长按拆为多段暂停会低估真实跳跃/墙跳表现。故关键连续动作改为在原Play内用有界、逐游戏帧的真实Keyboard输入调度，不写玩家Transform/速度/能力/事件、不旁路接触或伤害。仅在测试输入助手的按键/截止时间字段调度，单段最长5游戏秒/60墙钟秒，完成或失败自动暂停。内存执行源码与结果均落为cs.txt/json，不新增或修改项目C#；游戏帧循环代替Editor低频轮询，避免错过短接触窗口。旧分段失败保留，不作为改布局硬障碍的充分依据。新连续Crossroad-climb在1.63游戏秒、未额外挥旗，以朝墙竖直跳通过上层，见Crossroad-continuous-climb.json。Crossroad Left/6→Travel Right/3真实进入并落稳(208.551,145.390)，见Crossroad-Left6-continuous.json。

TravelWithMantis第一次接近误落载具边缘，首风未覆盖载具，测试未计通过；第二次确认草地支撑后实际左风驱动并真实登乘。已有累计登乘触发的原返回影响首次完整路线，死亡失败保留。死亡恢复后载具Returning=false、SitCount=0，再从原右检查点完整复测。另两次离车后上台失败触刺，Travel累计3次死亡（本段继续前recoveries=3），并未调整关卡或运动参数。

最终连续验证：右口检查点→清右柱到真实草地发左风→登乘受风螳螂（HasRider=true）→原向上蘑菇真实载具弹射（LastLaunch.SourceId forest/31322592，持续承载）→左向渡行→离车普通跳→空中转身发风并长按跳缓降→左台壁→保持朝墙的FW竖直墙跳→左上台地(176.421,152.390)ground=true，健康100，FW/事件/唯一玩家保持。最终本次检查点至左高台无死亡；历史失败未删除。见TravelWithMantis-first-wave-board-r6.json、ride-left-wall-held.json、left-plateau.json。暂停或字段判定过严导致的bounded/approach失败也保留，不伪作通关。

forest-sticker-11真实Collected=true、Commits=1、LastSaveSucceeded=true、无错误。正式Save→Return→Continue原RunId保持，收集1/背包1；推进0.6游戏秒后Collected=true、Commits=0、触发器关闭，未重新发放，见sticker11.json、sticker11-reloaded.json、sticker11-restored-ready.json。本次Continue按本房实际原检查点恢复右口(210.5,142.390)；该保存恢复不计为左高台到右口的物理返程通过，物理返程仍待补。Travel Right/2独立高入口、贴纸1及该高支线待继续。运行观察计数随正式Continue重建，0不代表此前无死亡。


## 2026-11-08 Travel 高入口往返、贴纸1与 Crossroad 上行补测

保持原 forest-start-09 Play。Crossroad 左侧绕柱连续朝墙竖直跳，Left/5→TravelWithMantis Right/2 在 (210.951,152.390) 稳定落地。高支线实际跳起收集 forest-sticker-1，Collected=true、Commits=1、LastSaveSucceeded=true；随后真实 Right/2 返回 Crossroad (213.985,152.390)，健康100。贴纸1的正式 Continue 后去重恢复尚未补验，不与已完成的贴纸11持久性混写。左高台到右低口物理返程仍待测。

Crossroad 左柱顶上方存在原低顶，普通跳先碰顶，横移会触发蒲公英向左弹射。flagjump-wind-flower 初试卡在定位且触花回落，r2/r3 已真实记录 FlagJumpCount 增加、InWind=true、LaunchEnabled=false，但未接上上方木台，均为 bounded 失败，不计通行，不据此判定布局必须修改。r3 最终回落下层，随后无输入自然落稳 (240.161,128.390)，健康100、recoveries=0（本次 Continue 后计数；历史21次恢复未抹去）、真实 FW/事件保持。当前转验 Crossroad 右侧原路线，未改地形或能力。


## 2026-11-08 贴纸1持久性、休眠音频错误修复

Travel 贴纸1已通过正式 Save→Return→Continue：原RunId保持，收集及背包各1，恢复后 Collected=true、Commits=0、触发器关闭，证据 forest-start-09/TravelWithMantis-sticker1-reloaded.json、sticker1-restored-ready.json。正式存档累计deaths=25；此前本09段历史21次是该段恢复统计，不是含更早轮次的存档总死亡数。两者分开保留。

继续Crossroad右路线的有界输入均未通过，失败及回落Rest保留，不计木台/上层通行。Console发现WindwardRoomResidency构造器无条件读取AudioSource.timeSamples，空剪辑源会报错。仅改为a.clip!=null时读取，否则记录0；原Restore本已检查clip，其他休眠恢复流程不改。真实进度通过原codec归档 earned-before-residency-fix.bin，再停止09会话以加载代码修复。已主动MCP请求编译，域重载完成；加载程序集MVID 62341907-e579-4ed7-b2c6-f72669f560fd。新建临时独立场景验证无clip音源休眠/恢复成功，随后关闭临时场景，不碰正式场景。fixes/residency-null-clip-regression.json记录。

仅为代码修复启动forest-start-10，同一个正式非review/非诊断入口。使用原codec解码真实归档、原SaveAsync落入隔离槽、原Continue恢复，RunId e0eb80d3608d45d69eb8e62eebe3c535、五贴纸、FW、解锁事件、deaths25均保留。Continue会正常更新challengeSeconds，因此after-Continue编码byteIdentical=false，不能声称该时点字节一致；archive-progress-comparison.json确认唯一产品字段变化为challengeSeconds，没有编辑产品进度或玩家位置。当前恢复Crossroad实际原检查点(235.5,128.390)，继续右侧上行。线上未发布本轮修复。


Crossroad右下层外侧起跳复测通过：初始从原检查点走到(237.21,128.390)，普通跳→朝墙竖直跳→0.05秒转换窗口内保持Space转向→空中左风回弹右方→再次朝墙竖直跳→原木台(238.457,138.390)ground=true，健康100、无新增死亡，见forest-start-10/Crossroad-right-wood-full.json。早先起点过近会碰悬挑底面；转换过晚未恢复首竖直分支会向外墙跳。失败保留，不推断为能力不足或硬布局错误。本次未新增布局修改，继续右侧上行。


## 2026-11-08 Crossroad 中央塌落台、Right/5 与 PlatformlessJump

右侧中台(248.985,143.390)→悬挑前墙滑至145.01→向外墙跳绕底→左风回弹回右壁→下一次墙跳向左，实际落稳中央原塌落平台(241.901,153.390)。首次clearance脚本以更高木台为目标，虽然frames在52.331–52.565记录ground=true，后续又走出平台，整段仍保留失败；随后独立重跑central-collapse-arrival在落稳时暂停，success=true，不能将早期整段改成通过。

从真实塌落台普通跳直接上原右木台(246.065,155.390)，随后行走/回落到Right/5→PlatformlessJump Left/1，进入后(255.745,152.390)ground=true、健康100、FW/事件/唯一玩家保持，Crossings1，无新增死亡。证据forest-start-10/Crossroad-central-collapse-arrival.json、upper-right-wood.json、Right5-PlatformlessJump.json。Crossroad上部其他接口、左花衔接保持待测；没有改这些关卡布局或能力。PlatformlessJump已激活原入口检查点，开始关内实测。


PlatformlessJump入口→短阶梯→左木台(263.449,156.390)通过。木台靠左起跳会碰原悬挑底面，移到264.22后真实触发原右向蘑菇，再触发第一朵花左弹。直接从左弹后补旗飞第二朵花的两次尝试落底刺死亡，已自然恢复2次，真实FW/事件/贴纸保持，未调整布局。

随后改为第一花左弹→左风向右回弹→在第一花中心270.95回落，实际中央上弹(0,15)；再向右到第二花，先左弹，补旗回接277.53中心，实际第二花上弹(0,15)。forest-start-10/PlatformlessJump-first-central.json和second-up-launch.json记录真正中央上弹；second-central.json文件名仅是目标，实际记录(-15,10)左弹，不可按文件名写中央通过。

从第二中央上弹后补旗已越到尖刺柱上方，但提前刹车在(286.709,165.390)碰柱顶右缘尖刺，第三次死亡，保留right-collapse.json失败。已完成自然恢复，开始延后刹车的复测；尚未落稳右侧塌落台，不计房间通行通过。未新增地形/机关/能力改动。


## 2026-11-08 PlatformlessJump右线、上层返回及Left/0通过

前三次失败后重跑入口至两花中央上弹，right-collapse-retest.json实际越过柱顶尖刺并落稳右侧原塌落台(287.913,156.390)，健康100、无新增死亡。FW上右侧原窄边沿(290.033,161.390)成功。初次右蘑菇直跳碰悬挑；后续向外跳未先清完上次暂停输入/跳跃缓冲，回落底刺为第四次死亡。自然恢复后重跑正向路线，边沿松键0.3游戏秒落稳，再A+Space向外跳，实际触发原右侧蘑菇(-20,10)，见right-mushroom-neutral-retest.json，不修改机关/能力。

原右蘑菇→空中朝右发风向左回弹→第二花中央上弹(0,15)→再向左补旗→第一花中央上弹(0,15)，健康100，见upper-return-second.json、upper-return-first.json。第一次接左顶口时补旗过晚，掉高度后碰原左上尖刺，第五次死亡，Left0-Crossroad.json保留失败。没有通过“关危险/传送/写速度”救回。

自然恢复后独立重跑入口至第一花中央上弹，再于(268.28,166.50)高位发风，回弹向左；(261.66,166.39)上层支撑ground=true，再Left/0→Crossroad Right/3，在(253.464,166.390)ground=true落稳，健康100、FW/forest.unlock.wall-tech.v1/唯一玩家保持。见Left0-Crossroad-high-wave.json。本次入口→第一花→左顶口连续尝试无新增死亡；右侧全机制循环已验证返回第一花，但不把第五次失败之前整段写为零死亡通关。全房本轮历史5次死亡保留，未改PlatformlessJump布局或物理。当前继续Crossroad上部贴纸/后续接口。


## 2026-11-08 Crossroad贴纸12持久性与上部待测

贴纸12实际Collected=true、Commits=1、LastSaveSucceeded=true，正式Save/Return/Continue原RunId保持、记录/背包各1，0.6游戏秒后Collected=true、Commits=0、触发器关闭，见Crossroad-sticker12-saved/reloaded/restored-ready.json。六贴纸4/5/8/11/1/12保持，存档累计deaths30（本10段Platformless5次，09段历史21次另记）。正式Continue重建运行观察计数，不称全程零死亡。

PlatformlessJump Left/1→Crossroad Right/5的真实反向进入也已通过(253.232,152.390)。Crossroad上部贴纸平台向左下穿、中央高台接续尚未通过，均安全回落而无新增死亡；未修改布局。上部塌落已实际Hidden/WaitingForClearance，其相邻实心角边仍可支撑玩家，不能把站在角边误诊为塌落碰撞未关闭。中央上台贴壁墙跳在上方Box边缘碰顶，稍后过早向左的挥旗又撞到下方悬台底面。backoff脚本后来误等到下层其他左墙的bounded失败保留，不作有效目标墙测试证据。后续输入控制须限定目标墙坐标，继续验证，不据此宣称确定布局不可达。

为了复测上台段，经正式Save/Return/Continue回到已激活的Platformless入口检查点；该菜单恢复仅测试准备，不计物理返程通行，不写玩家坐标或进度字段。Crossroad上部各接口继续pending。


## 2026-11-08 Crossroad中央高台、上层屋顶与Right/2通过

从右木台先竖直起跳再左移发风，实际接到中央悬台右壁(242.015,161.074)，见central-upper-wall-ready.json。真实按键短向外退开后朝墙跳到(242.015,163.780)，随后与右侧上台脚换向墙跳，落稳中央高台(240.565,164.390)，健康100，见central-wall-backoff-jump.json、central-double-wall.json。输入保留原框架按键缓冲、暂停和碰撞行为；没有修改玩家坐标/速度、能力、事件或关卡碰撞。

三组隔离物理夹具分别比较分块Box与Composite（含Continuous及先贴壁再上升），均未复现此前碰顶。它们不是实际玩家通行证据，也不足以确认接缝缺陷。故没有合并/修改正式碰撞体；夹具对象已销毁，临时local-physics场景请求卸载。实际通过仍以原场景真实键控为准，不将“疑似分块边缘”写成已确认游戏bug。

中央高台→普通跳→朝墙竖直跳→0.05秒内转向恢复首竖直分支→空中左风回弹→再朝墙竖直跳，落稳上层屋顶(244.457,174.390)，upper-right-cap.json成功，无新增死亡。沿原台阶Right/2→WindAboveMantis实际进入并落稳(258.013,178.390)，Right2-WindAboveMantis.json，健康100、FW/真实事件/唯一玩家保持。Crossroad Left/2通往连接房/Falling、左上花的独立补验仍pending。


## 2026-11-08 WindAboveMantis与EndOfForest真实主线通过；安全区修复接续

WindAboveMantis先由正式Continue回原入口检查点（仅准备，不算物理返程）。在原静态地面发风，真实骑上载具，载具从x267移至278.07，携带玩家接触原蘑菇1368918420，CarrierLaunched在HasRider=true时提交LaunchCount1；随后实际跳离载具、触发上花，再补旗落稳右岸(290.557,184.390)。两花在左风中均InWind=true/LaunchEnabled=false，到期后均恢复；右检查点落稳后实际Right进入EndOfForest。证据forest-start-10/WindAboveMantis-wind-board-mushroom.json、carrier-to-flower、flower-right-bank、both-flowers-wind-cycle、Right-EndOfForest。无新增死亡，未改内容。早期left-support有界失败仍保留，不替代载具证据。

EndOfForest原阶梯、第一高差补旗落稳(315.649,190.390)、第二高差补旗落稳(333.266,194.390)，最后到出口落脚(337.198,194.390)，健康100，无新增死亡。forest-exit的Accepted0，当前隔离Level不在ThreeThemeRoute接收源中，routeBound=false；本轮只报告物理出口到达，不能报告森林→山顶转场通过。

停止Play前已原样编码归档earned-before-safe-region-fix.bin，SHA256=395080e749ea71b88005c2577a882393c5b829f500b8af3fd62e5999de7f98a8，1525字节，原RunId e0eb80d3608d45d69eb8e62eebe3c535，实际FW与forest.unlock.wall-tech.v1，贴纸4/5/8/11/1/12，累计deaths30。后续仅用正式存档API原样恢复，不手写能力、事件或玩家位置。

发现ForestHost两个Safe区仍留原世界坐标，已按各原检查点到当前保存检查点的刚性差值修复：Rest (207,96.975)→(217.5,104.725)，Crossroad (226,120.975)→(235.5,128.725)。仅移动这两个区域Transform，尺寸2×2.550003、Safe/优先级/身份不改，不再移动房间、检查点、端口或地形。原Host备份.utmp/passability-20261107/ForestHost-before-safe-region-fix.unity；MCP保存重开proof fixes/safe-region-saved-reopened.json。资源刷新已提交，Console无Error；实际安全区计时/编辑资格增量复测待执行。

曾尝试中段入口includeNeighbors=true，正式Analyze拒绝：三个F阶段前序房能力不可达。保留拒绝，不放宽门禁；没有生成该方案资产。仅为Rest/Crossroad安全区创建includeNeighbors=false的非review Profile单房入口，全部外部门关闭，只能用于安全区增量测试，不能算自然跨房或整图验收。

山顶图HasAbilityRules=false，十房AbilityProfile为空，现章节/ExitLocal仍LegacyDiagnostic。按原模式保护边界，尚未静默迁移为Profile；山顶真实FW/事件验收及章节接线仍待具体采用方案。森林未覆盖支线继续保留pending。本批新证据尚未同步妙搭发布。

## 2026-11-08 安全区实际修复通过与FW支线入口
Rest区内停留delta0、CanEdit=true；离开后Challenge计时恢复且CanEdit=false；原台阶正常跳跃回区后delta0/编辑恢复，Rest-safe-outside-and-jump-reentry.json success=true。前两次直走遇台阶有界失败及一次错误起点（实际已在Challenge）的脚本失败保留，未改地形。Crossroad-safe-clock-and-boundary.json完整区内→走出→走回success=true，区内两次delta0，区外delta0.9901429。均健康100/无新增死亡。
单房EnterAsync在同Host尚有玩家时被正式覆盖层规则拒绝，未绕过；按正式RequestReturnAsync后EnterAsync完成，原RunId/FW/event/六贴纸保持。旧全图中段入口不可达规则不改。FW子图第一次因MushroomForest依赖JumpMushroom被Validate拒绝，未保存；排除这组与两个F房后15原FW房16原边的隔离增量图Capture/Analyze通过，资源保存刷新重读通过、Console Error0。详见forest-fw-branch-test-plan.md与fixes/fw-branch-entry-saved.json。所有原19房21边图/RoomDefinition不变，子图测试不代表原整图验收，Top/0仍保留原路线补验。
当前branch Level已从正式菜单加载Crossroad，尝试左侧上行两段输入脚本有界失败并安全回落Rest，无死亡；并未确认新的布局缺陷，准备正式检查点复测。

FW支线左线接续：first-ledge若过早横移会撞悬台底，wall-gate-observation改为正常跳后延后横移并在仍贴壁时松/再按跳，已落稳(229.043,135.390)，其后central-upper-step实际落稳(228.591,142.390)。继续left-upper-approach→left-inner-column→left-flower-column已落稳左花下台(217.249,158.390)，全程无新增死亡。left-wall-wood脚本目标高于实际151.39木台而有界失败，按局部通过记录不改旧失败。
原左花真实Accepted=(-15,10)已捕获；随后连续补旗第一次在IsLaunching=true时提前按J被正式CanWave消费拒绝（Generated不增加），保留continuous-recoil失败。respect-launch-gate等待CanWave后实际Generated+1，但未接到指定上壁，安全回落Travel上入口，再次实走Right/2返Crossroad。尚未完成左花→上木台与Left/2高口，不改布局，不把动作脚本失败当成关卡故障。


## 2026-11-08 Crossroad左花→上木台通过

地面向右发风真实停用原花（InWind=true/LaunchEnabled=false），自动回弹到下台后，立即正常跳/墙跳攀回左花台，在风弱化1.5秒内走至x219.24，实际JumpWindow.CanJump=true（台边土狼时间）起跳。之后真实墙跳接上木台，(220.015,163.390)ground=true/health100，success=true，见forest-start-11/Crossroad-left-wind-reclimb-edge-chain.json。机关、风寿命、能力和地形均未改。早期disabled-flower-edge-jump执行前花已恢复，名称不是停用证据，整段失败保留；ground-wind-edge-jump未在时限内重新攀回而失败也保留。上木台已通过，Left/2连接房仍待上部高柱通行，首轮普通跳直接接柱高度不足，有界失败、安全回落同层。

## 2026-11-08 Crossroad Left/2、连接房及Falling入口通过；单向接缝修复
左柱左壁首竖直→早转向恢复资格→左风回弹→再墙跳，(219.053,174.390)落稳，两次复测通过；右壁单跳高度不足的失败保留。柱顶直接跳Left/2碰头顶悬块而失败；先实际走至(217.77,174.38)且CanJump=true，再正常跳，落稳入口木板(215.275,176.420)，随后正常跳过门槛，Crossroad Left/2→连接房Right/2落稳(209.635,177.390)，连接房穿行4.3667秒→Left/2→FallingMantis Right/3落稳(166.828,176.390)。证据forest-start-11/left-pillar-left-face-chain[-r2]、Crossroad-Left2-left-edge-takeoff、connector-arrival、FallingMantisApproach-Left2-FallingMantis。全段无新增死亡，不改房框或连接。
FallingMantis入口平走卡住，经物理接触证实共面一格单向Box内缝产生法线(1,0)，且原木板和BatchOneWay重复；并非墙传感器、动作接管或能力问题。真实跳跃临时越过接缝激活原检查点forest/608916339/...，不计平走通过。归档earned-before-oneway-seam-fix.bin（1665 bytes，SHA256 1777d2cc128c3d17064803a8ad022c5cc982817f3dab1f6ffa0a8861d17fa656），原RunId、六贴纸、FW/event、deaths30与branch Level保持，停止Play仅用于资源修复。
已保存修复入口4格木板和同结构载具停泊3格木板：停用14个重叠分块Box，保留原身份/美术，各用一个原几何并集的真实单向Box，层/材质/top不改；保存重开合计2个有效Box、14旧Boxdisabled核对通过，MCP刷新idle。首次重开验证脚本引用了已销毁的旧root而报错，实际保存成功；只补只读重开核对，未重复创建或应用修复。备份/计划/前后证据见fixes/FallingMantis-oneway-seam-*。平走、上穿/落脚、载具实际路线与贴纸9仍待复测，未报整房通过。

## 2026-11-08 Falling单向木板修复实际复测通过（限定范围）
forest-start-12从原FirstStep Profile入口必要重启，使用正式存档API原样恢复earned-before-oneway-seam-fix.bin，Continue前编码byteIdentical=true，原RunId/实际FW/forest.unlock.wall-tech.v1/六贴纸/deaths30及Falling原检查点保持，记录actual-archive-restored.json。不从新轮种入事件。
修复后真实正常跳上EntryWood并落稳，随后纯A/D双向平走跨过全部原内缝（x166.80→163.88→166.80），全程ground=true、y176.390，success=true。fixes/FallingMantis-oneway-seam-after-real-input.json仅EntryWood向上支撑法线(0,1)，原水平内缝阻挡消失；跳跃落脚通过。尚未完成从下方上穿的真实测试、载具停泊段实际离开/弹射及贴纸9整线；不能报告整房通过。当前Play12暂停、隔离进度保持，开始原载具路线。

Falling载具停泊复测：原左风StrongBits1驱动载具，实际整体Box最大x146.418 < 停泊段左端146.5，y从180.155降至169.92，已物理离开平台并正常下落（fixes/FallingMantis-carrier-park-departure.json departedPark=true）。left-wind-carrier-leaves-park脚本错误要求中心x<145，而实际145.018已完全离台，整段有界失败保留，不改成success。该次无骑乘、无蘑菇接触，不能算机关整线通过。下一次更靠左空中发风虽使载具移到142.47，但仍未碰蘑菇，LaunchCount0，left-air-wind-mushroom-carrier失败保留；准备从检查点更左侧重试，未改机关参数。

Falling更左空中发风复测已真实触发原方向蘑菇对载具弹射：left-air-wind-mushroom-carrier-r2.json success=true，原source61974402，LaunchCount1，速度(15,10)，触发位置(141.93,172.80)，HasRider=false；玩家在原检查点台(161.064,174.390)groundtrue/health100。只证明风→载具下落→蘑菇事件链，未报骑乘通过。原失败保留。继续正式检查点复测初始停泊台真实登乘，再走后续收集。

初始停泊台接近park-right-post-approach在到达post之前跌入原上层危险带，实际死亡1次；natural-death-recovery-1已自然完成死亡/原检查点/世界恢复，health100，FW/event/六贴纸保持，累计deaths31，观察recoveries1。没有传送、关危险或改速度救回。此前累计30不覆盖本次；未声明骑乘通过。正在从更靠左原入口帽沿调整正常跳与补旗时机，未修改布局。

Falling其后两次接近原停泊笼失败，其中post侧有原危险条（x149.4998..150.5002,y179.25..182.5），不将此作为普通可攀墙。natural-death-recovery-2与3均自然恢复完成，累计deaths33/recoveries3，FW/event/六贴纸保持。
已改沿真实风→蘑菇回弹链路，在载具右行后登乘：mushroom-launch-for-rider复测原source/LaunchCount1，board-after-original-mushroom.json success=true，HasRider=true且玩家Support.Source==carrier.Support，(152.668,172.517)ground=true/health100，载具(152.58,171.08)、下行-4。随即真实跳跃/补旗脱离，rider-jump-back-right-checkpoint.json success=true，(160.360,174.390)原检查点台落稳，无新增死亡。该主机关循环已通过；贴纸9/下层三花与从下上穿入口木板仍待独立验证，未报整房全部通过。继续物理Right/3返程核对。

FallingMantis Right/3实际返连接房已通过，原检查点→上入口木板→正常跳过门槛，(172.848,177.390)groundtrue，Right3-connector-return.json success=true。无新增死亡；主风/蘑菇/真实登乘/安全离载与入口返程通过，支线贴纸9及下层三花仍pending。现继续连接房→Crossroad物理返回，之后验证其他独立支线。山顶原装配仅FW但无Profile，已生成summit-fw-candidate-plan.md并等待用户范围选择，不静默改变原Legacy模式。

## 2026-11-08 Top/0声明到达点失败及局部支撑修复
正式菜单进入非review Profile单房Top/0，原实获FW/event/六贴纸/RunId保持；(59.5,50.41)无输入0.6游戏秒下落到(59.5,44.571)，ground=false，声明支撑确实缺失；宽Composite.bounds导致旧静态结果假阳性，不将其当通过。Single已有连接外门生成正式关闭门，Top/0 gate[57.5..61.5]×[53..54]；单房不作自然跨房证据。
原样归档earned-before-top0-landing-fix.bin（1656bytes，SHA1bd091058d37f43a95bec2854aae8cd7ac6653b30f9af85c888a5015410a1565，deaths33）。停止Play12仅为资源修复。保留房框/门口/到达坐标/原检查点/Web13/14，增加单一原木板素材的真实单向薄板x[59,61.5],top49.5,厚0.2，左缝[57.5,59]宽1.5；此前真实下落x58.01497身体最大58.51497，原下落路径未被覆盖。保存重开、原GUID270ae6...、原Top0spawn、Web13仍(68,44.35)核对，MCP刷新idle/Console Error0。fixes/MushroomForest-Top0-landing-*为计划、失败与落盘证据；实际到达/下行/返回增量复测待续，未报通过。

Console更正：上述Top0补板段写Console Error0在实读本轮之前，随后实读发现1条Sprite Tiling错误：原platform.png是Tight mesh，不支持Tiled。已保留该错误并改新板为3段普通Simple Sprite（两整格、一半格），原素材导入设置不改，碰撞范围保持。重新保存并清空已记录旧Console后再刷新/重开/读取本轮新错误；未在错误未处理时启动Play。

Top0修复纠错：Play13复测发现普通Sprite模式切换自动将新增板根scale.x改成2.5，Box自身width2.5导致世界width6.25，实际边界x[57.125,63.375]，堵下行缝。此前同调用内未SyncTransforms读到缓存bounds，重开验证未在渲染修正后复查世界尺寸，属本次新增板配置错误。fixes/MushroomForest-Top0-unintended-scale.json记录真实结果。forest-start-13/declared-arrival-supported虽落稳，但宽板几何非最终，整组Top0左缝/上穿测试不计最终通过；失败保留。将仅新增板根scale改1，显式SyncTransforms，保存重开二次核对最终世界范围，再完整增量复测。原房框/port/native木板未移动，无新增死亡。

## 2026-11-08 Top0最终几何增量通过，准备原完整图Continue
Play14恢复前归档byteIdentical=true，实际根scale1与Box世界x[59,61.5]/top49.5现场核对。declared-arrival-supported.json pass=true，原(59.5,50.41)落稳50.390。left-gap-natural-fall.json success=true，原x58.015路径实际自然落至45.076，健康100。首个仅两跳返回高度不足失败，保留；随后FW-zigzag-return.json以真实FW交替墙跳上行，记录从下穿过新板的正速度与body跨49.5，upThrough=true，最终(59.463,50.390)groundtrue/health100。无新增死亡。新板画面MushroomForest-Top0-final-runtime.png已核对，Console Error0。Play13宽板结果不计最终通过。
为复核新板后的完整图Top0跨房，利用正式CheckpointOwner本就识别所有Room.ActiveEndpoints的TrialEntryCheckpointId。将临时MushroomForestTop0测试Level改引原FirstStep起点的完整图Trial（原SingleTrial保留），沿用现有LevelId与真实存档Top0恢复点，经正式Save/Return/Continue；完整图Capture/Analyze仍从正式FirstStep起点执行，不放宽中段Analyze、不种事件、不改存档字段或玩家位置。原房图/能力Profile/正式路线均不改。此项尚待执行/验证。

## 2026-11-08 新板后Top0完整图往返与隐藏墙最终通过
正式Save/Return/Continue原样实获进度后，完整原森林图19房21边恢复在Top0登记检查点，原起点FirstStep、Profile/非review、includeNeighbors=true，Top0正式门因实际FW/event资格开放，未种事件、未修改存档。full-graph-up-StandOnMantis.json从新板真实普通跳/墙跳穿Top0→Stand Bottom0，(61.223,57.390)稳定groundtrue；Bottom0-full-down-MushroomForest.json又沿x58.015原缝落回本房至36.404，健康100，隐藏墙真实Revealed=true/RevealCount1。
长返程首次只瞬时到Stand后高度不足又落回，full-return-to-Stand有界失败保留；第三跳方案full-return-third-jump.json success=true，最终Stand内(79.717,57.390)groundtrue/health100。该段额外经过Stand下通道，不能当作上层载具路线的新证据。final-summary.json记录隐藏墙Alpha0及实获FW/event/六贴纸、累计死亡33。新增板后的Top0到达、原下行缝、单向上穿、完整图双向通行与长回落均已通过；MushroomForest危险区Polygon修复的真实致死/自然恢复/避险证据沿用Play09（该危险区未再改变），Stand上层主载具证据同样按未变场景哈希沿用。下面继续未覆盖贴纸/支线，不将旧失败改写为成功。


2026-11-08 接续：MushroomForest Top/0 最终缩放1版已实际通过落脚、左缝回落、单向上穿、完整原图至 StandOnMantis Bottom/0 双向通行及长回落再返。实际FW/event、同一RunId、6贴纸、累计死亡33，Console无错误。现继续 FlyingMantis Top/3→LonelySticker Bottom/1 支路；上层首次尝试未通过，未新增死亡。山顶隔离候选等待既有选择回复。新修复尚未重新发布妙搭。


### Play14 FlyingMantis 补支路继续（尚未通过）
- 同一 Play，无重新启动、传送或能力/事件授予。正式独立入口仅作准备；MushroomForest 的原图通行证明保留。
- 上层左台受笼体实体墙/顶板限制；两组墙跳有界尝试未通过，未据此修改布局。controlled-landing 实际上到 (147.34,97.39)。
- 原右向风确实驱动载具离笼；held-aim-route 及 wood-to-island-after-drive 实际安全到下层岛 (152.649,83.39)。
- 下层普通绕行、过早/过晚旗回弹、直接右跳触碰危险区及环境风滑落，共新增5次实际死亡，全部自然恢复至原检查点。累计死亡预计38（33+5）；最终存档计数待正式读取，不以观察器重启次数代替。
- DandelionBounce 的 ContinuationEntries/Level 并不存在，菜单进入返回 false；没有当作通关或加载成功。随后在原 Play 菜单用经存在性检查的 FlyingMantis Level 正式 Enter 恢复，未重新启动 Play。保留菜单失败及恢复 JSON。未修改场景或 PlayerConfig。
- FlyingMantis Top/3→LonelySticker Bottom/1、贴纸及返回仍 pending；下层载具主线既有通过证据不替代新增支路。


本轮后续记录：FlyingMantis 已复测下层岛、原风驱动载具离笼及停靠、真实登乘（HasRider/Support一致，健康100）。离载被右侧原蘑菇反向弹回后触险，Top/3→LonelySticker Bottom/1 仍未通过。新增7次实际死亡均自然恢复；正式 Save/Read 核实累计40、6贴纸各一、真实FW/event同RunId，归档SHA ad4d27d4bfc5c965a629622e03655894000b310fccdad6a4598f429b9ac52168。当前同一Play暂停于原检查点(141.5,94.39)，健康100、接地、Console0错误。场景未因本支路尝试修改。新增修复尚未再次同步发布妙搭。


用户已明确授权山顶隔离FW候选。十房副本仅Profile字段不同，原Scene/房框/端口不变，9边10状态Analyze/Capture通过，20份plan/trial-presets回执已写。森林Play14正常结束及清理完毕；实际40死亡/6贴纸归档保留。山顶尚未实际通关。


山顶Play15：恢复40死亡/6贴纸归档在Continue前byteIdentical=true，同RunId实际FW/event进入候选，无授予。MoveWithCloud主线真实风启云、空中追云登乘、悬柱下方乘云、到期前离云、墙跳右岸与Right0→WallAndJump Left2实际通行通过，接地健康100。1次失败死亡自然恢复，累计41；反向与云到期恢复未覆盖。当前WallAndJump继续。


WallAndJump候选主线通过：塌台右缘起跳，真实0.05秒墙跳转换窗，换边墙跳越刺，悬柱下方穿出，保留F接右岸(51.749,1.640)接地健康100。六次失败死亡全部自然恢复；候选累计7次新增死亡，预计总47，待正式存档核对。无场景/能力参数改动。出口接房继续。


FromWallToCloud主线与Right0→TwoCloud Left2实际通过：墙跳/挥旗登原云，原正式旗跳窗口FlagJumpCount=1，驱动并再登移动云，乘云→跳至右岸→跨房接地健康100。1次死亡自然恢复，候选累计8次新增死亡，预计总48待存档。场景/能力参数无改动。已进入TwoCloud。


TwoCloud主线实际通过：第一云真实旗跳发风再登乘，乘云接右墙FW/F换乘第二云；第二云实际登乘，左上墙竖跳早转换越到右岸，(136.063,32.64)接地100。另有真实右墙跳回第二云成功，避免了一次死亡；两次失败自然恢复。候选新增10次累计预计50待正式保存。第二云独立启动/到期未验，不把承载当全机制通过。场景/参数未改。


Play15阶段核对：前四房与前向接房通过，FollowCloud部分通过（原云登乘、真实旗跳/风启动）而跟云再登乘及上层FW通行未通过。四次新增死亡均已自然恢复原检查点，候选累计14次，预计原累计54，正式Save/Read另核对。无山顶场景/机关/能力参数修改；10原Room与10源Scene SHA与创建前相同。后五房运行待验；原Legacy/正式章际转场/旧档迁移未采用。


2026-11-08 山顶候选当前状态：十房隔离FW副本已保存，10原Room/Scene指纹未变，原Legacy无Profile且正式路线不变。前四房主线及前向接房通过；FollowCloud尚未通过，后五房未测。Play15暂停在FollowCloud原检查点(148,30.64)，接地健康100。正式Save/Read核实同RunId、54死亡（本候选新增14，均自然恢复）、6贴纸各一和实际FW/event；归档 earned-after-summit-four-room-validation-15.json，SHA 0cacb660a9197b3f6c9094f6bc710b5cd3fabd940b62b8ddcc1210eb06f5c9d6。Console0错误。本轮仅测试资产/文档，无项目C#或山顶场景修改，无正式采用或新发布。
下次先读current-state核对现有暂停会话；不要重复Start或重复恢复旧40死亡归档。山顶runtime制作回执待下次必要Edit时补写，不为回执额外停止当前Play。


FollowCloud真实FW通行通过（前向接口继续）：原左墙蘑菇 summit/151652960/... 在墙跳上升期间自动(20,10)弹射，真实Accepted事件已捕获；IsLaunching结束/CanWave=true后新F，接第二柱墙跳至(166.749,45.64)，普通踏面内起跳+空中F至右岸(181.269,40.64)，健康100。原云直跟再登乘仍未通过，不计全部机关验收。早先把被蘑菇打断的墙跳与门禁吞键当作输入/布局问题的推测已纠正，不修改源参数或场景。本轮新增2次自然死亡恢复；Play15累计16次新增，预计总56待正式保存。


JumpToOtherSide实际FW通行通过：第一刺柱跨越并落原塌台；第二刺柱竖跳达到>49.5高点后新F，右岸(222.225,47.64)接地健康100。4次失败均自然恢复，不据条件未触发或低点发风修改布局。无资源/C#变化。Play15累计20次新增死亡，预计总60，后续正式Save核对。前向接房继续。


FollowCloudToOtherSide主线通过：真实云登乘/旗跳启动再登乘；第一刺柱FW/F后重新落回移动云（HasRider=true/CloudStarted=true/未到期），跟云至第二起跳点，第二刺柱FW/F到右木(265.645,52.64)健康100。0新增死亡，无场景或参数修改。前向出口台阶继续。


NearTop主线/Top4→VeryClose Bottom0完整跨房及支撑落地通过，1次初台边缘惯性滑落自然恢复（候选累计21次新增，预计总61待保存）。新策略曾错误把VeryClose稳定到达高度写成>78，旧策略success=false保留；实际既定R2到达点是(309.5,77.66)，当前(310.485,77.64)ground/health100、脚底76.765，ContactPoint向上支撑法线为1，独立原始支撑JSON佐证，未移动出生/支撑或修改Scene。上方原checkpoint也已实际激活。VeryClose继续。


VeryClose原R2主线通过：Bottom0支撑→左台阶→第一底刺间隙落中台→第二间隙落右岸→最终高阶，健康100/0新增死亡，Right0→Top Left1继续。所有部分有界未达目标记录保留并用实际后续段补验，无场景修改。

## 2026-11-08 最终更新：山顶隔离 FW 主线完成

FollowCloud 及后五房已按实际 FW 能力、forest.unlock.wall-tech.v1 事件门禁完成真实按键通行。结合此前四房证据，山顶隔离候选累计 10 房主线及 9 条前向连接通过。详见 [逐关结果](summit-fw-candidate-results.json) 与 [最终暂停和保存核验](summit-final-pause-and-save-verified.json)。

FollowCloud 使用原定向蘑菇，等待发射门禁解除后重新按 F，再墙跳越柱；JumpToOtherSide 经原塌落平台、足够高度的竖向墙跳及 F 越刺；FollowCloudToOtherSide 实际启动、乘坐及再次落回移动云，越过两根刺柱；NearTop 经原平台、上部竖井，从 Top/4 到 VeryClose Bottom/0 稳定落地；VeryClose 完成两处间隙、右阶梯及 Right/0→Top Left/1；Top 经原山顶阶梯到达原出口，在触发区内稳定接地，健康 100。

本轮无需修改项目 C# 或场景。10 个原 Room 与来源 Scene 的 SHA256 均与候选建立时一致；原 Legacy Profile 及正式路线保留，候选和原图 9 条连线一致。Console 核验无错误。未重复启动、未恢复旧档；Top 首次越过出口后，仅用本轮新保存的当前检查点经正式 Save→Return→Continue 在同一 Play/Run 重试，保留全部失败记录。NearTop 初次策略把到达高度误设为 >78，原配置实际为 77.66；保留该失败日志，以实际接地、碰撞支撑及跨房记录独立核验通过。

最终仍为 Play 15，暂停于 Top (385.7854, 93.6399841)，接地、速度零、健康 100。RunId e0eb80d3608d45d69eb8e62eebe3c535；正式 Save/Read 回读累计死亡 61、六枚贴纸各一枚，能力和事件保留，存档 SHA256 c84fa517117ca86ead7499cfc768dd18bbc8d4c48df6a077988f4812f871a41e。候选本次 Play 合计自然死亡恢复 21 次，其中本轮新增 7 次。

验收范围为隔离 FW 主线和前向连接。FollowCloud 柱下直接重新乘云辅助路线、全部反向/辅助路线未宣布通过。Top 原出口物理到达已通过，但候选未绑定正式章节路线，canonicalEndingAccepted=0；正式结局、Legacy 迁移和候选线上发布均未执行。本轮没有新增妙搭发布。编辑态正式生产回执留待下一次必要退出 Play 时更新，不为回执单独结束当前暂停会话。


## 2026-11-08 用户要求记录当前进度

已写入 [可通关性与联通性进度快照](passability-connectivity-status-20261108.md)，列明已验范围、未验清单、最后核验的暂停/存档状态及继续前防重复启动要求。本次仅文档更新，未操作 Unity。全项目验收仍未完成。

## 2026-11-08 新发现：地形运行视觉缺失

Top 298/298、NearTop 343/352、VeryClose 1764/1788 个地形视觉格当前 Sprite 为空，碰撞与格子保留。前述主线物理通行结论保留，但不能计为设计视觉验收通过；排查见 [地形视觉差异](terrain-visual-runtime-audit-20261108.md)。本次只读，尚未修复。

## 2026-11-08 地形显示临时恢复与方案

当前四房规则Tilemap受控刷新完成，Top/NearTop/VeryClose空Sprite均归零，逐格引用、变换、碰撞类型不变；截图与证据见 terrain-controlled-refresh-20261108.json、Top-terrain-after-controlled-refresh.png。暂停会话和位置不变，Console0错误。永久改点为内容加载身份校验后/Ready前一次刷新规则Tilemap；方案已记录，尚未修改C#或完成重载回归，不能记为永久修复。

## 2026-11-08 根因范围进一步定位

已两次观察同源隔离预览关闭后，后续真实帧销毁旧显示Sprite而新缓存仍活跃，Top298格视觉归空。普通重开/原生加载未复现，框架已有加载刷新；撤回缺少加载钩子推断。详见 [原因复现记录](terrain-visual-root-cause-20261108.md)。复现后四房已恢复且短步后空Sprite均0，同Play/Run，位置健康不变。无C#和正式场景改动；测试副本引用错误保留记录，不算正式场景错误。永久修复尚未实施。

## 2026-11-08 已修复预览关闭导致地形显示失效

新增项目编辑器生命周期处理，MCP编译及加载确认完成、Console0。Top/NearTop/VeryClose预览打开关闭后继续Play0.5秒，五房显示均正常；稳定前后布局/碰撞摘要一致，原10房源指纹和冻结JSON未改。测试结束回Edit，原61死亡六贴纸成果归档保留。网页用户确认恢复，未改网页或重发版。全项目通关/连通验收仍未收口。详见 [本轮报告](terrain-preview-fix-and-status-20261108.md)。

## 2026-11-08 Play16 继续森林剩余项

当前无旧Play，已启动独立存储并通过正式存档API恢复最新归档（Continue前编码逐字节一致），同Run e0eb80d3608d45d69eb8e62eebe3c535、61死亡、六贴纸、真实FW/event；再正式返回/Enter进入已有FlyingMantis测试入口，图仍引用FW子图含LonelySticker，无人工能力或事件授予。入口准备不算跨房。证据目录forest-start-16，保护33房Scene/Room及冻结rooms.json指纹。已实际走过左高台及塌落落木，正在补Top/3→Lonely Bottom/1；尚未通过。

## 2026-11-08 FlyingMantis 载具风接触问题（修复复测中）

Play16七次实际死亡均自然恢复，最新正式归档68死亡/六贴纸、同Run/FW/event，earned-before-carrier-wind-contact-fix-16.json。未通过Top3。实测站载具首次挥旗的强风下沿81.72、载具踏面81.70，间隙0.02230072，原查询从短暂命中转为false；顶部0.025感知带查询为true。证据carrier-actual-wind-lost-on-contact-skin.json。隔离合成查询在大坐标下原查询也命中，不能当作修复前失败依据，保留该对照。仅修改WindwardCarrierMotion.ReadWind顶部风感知，不改实体Collider/源布局/JSON/机关速度；已请求MCP编译，待确认新程序集和真实按键复测，不先标修复通过。

## 2026-11-09 Play17 端口局部与新问题

载具风顶部接触带修正已编译（Game.WindwardPlayer.Runtime MVID e7f486cc-9af7-430f-a07c-b8f5f6a057a0），真实右挥旗StrongBits=2，载具实际触发原上蘑菇及右侧反向蘑菇，事件日志已存；玩家整段到顶口仍未通过。Play17新增两次自然恢复，最新归档70死亡/六贴纸。建立隔离Top/3入口（只复制Level/Trial，仍引用原15房图；Capture/Analyze通过），正式入口准备不算默认主路。真实普通跳/墙跳Top3→LonelyBottom1跨房1次，并F辅助落原左检查点，健康100。
Lonely中层平台已通过，但贴纸柱接近脚本误从柱底撞头后未及时停止，角色从右侧未声明底部缺口落出，未触发死亡；失败现场保留，未算通行。已改测试策略按原验收中先竖跳再靠墙的顺序，并使用本轮当前检查点正式Save/Return/Continue恢复，不导入旧档、不重设能力。未声明底部出界不恢复另列运行问题待修复，不能靠补墙改布局掩盖。

## 2026-11-09 Play17/18 LonelySticker 与端口补验

LonelySticker 原左检查点→中层→贴纸柱顶部已用真实 FW 完成，贴纸7实际收集成功，原拾取时 LastSaveSucceeded=true；正式 Save/Return/Continue 后 Collected=true、收集ID/背包各一份，保留原六贴纸及真实事件。重载后的拾取组件 LastSaveSucceeded=false 是新组件未执行保存，不能据此否认磁盘保存。70死亡七贴纸归档 earned-after-lonely-sticker7-17.json。

Bottom/1→FlyingMantis Top/3→Bottom/1 连续往返完成，健康100，crossings=2，无死亡；只证明局部端口，不证明 Flying 默认入口可到Top/3。静态入口预检六项错误仍单列，未关闭或绕过诊断。

发现 Lonely 原右底未声明缺口下坠不恢复，未改地形/JSON/端口。新增图范围下界保护：整个人物低于整张图最低房框3米且下落时请求环境死亡，由既有生命FSM提交和正常检查点恢复；不以当前房框判断，保留正常下行通口。显式MCP编译并确认新 Player MVID 3846e903-faf9-4033-bdcf-9025e97c5172、Flow MVID 0dba591b-96c8-4ef3-b6cf-1e411fa063bb，Console0。为编译结束了Play17并启动隔离Play18，正式存档API逐字节继续本轮最新70死亡七贴纸记录，无旧进度回滚。真实按键走中层至右侧原缺口，下坠在人物顶部低于图底50.5后死亡，随后自动回原左检查点，生命100、recoveries=1、累计死亡71、七贴纸和真实FW/event保留。修复后端口再往返，crossings=2、无额外死亡。证据 forest-start-18；最新归档 earned-after-lonely-world-fall-fix-18.json。

Flying默认到Top/3、Lonely剩余覆盖、其他森林辅助/反向/贴纸、序章四房、山顶候选辅助/反向及正式章节/结算仍未全部收口；不得将山顶候选主路通过写成原Legacy或正式全流程已通过。

## 2026-11-09 Play18 JumpMushroom 两项补验通过

沿用实际FW/event正式进入既有独立单房入口（准备不算连通）。高贴纸尝试中触原右侧危险死亡，原检查点自然恢复，死亡72、八贴纸之前的七贴纸和FW/event保留，补验解锁后死亡恢复通过。未据失败改布局。后续真实路线：低台/墙跳到原上蘑菇，以实际输入制动停在28.45附近等落触蘑菇；升到27.31后先A 0.2秒，再D+J 0.07秒、A 0.25+0.3+0.08秒，落左上原单向板(20.189,26.390)，A+Space 0.3秒、A 0.22秒到隐藏平台(17.551,29.39)，Space0.18秒实际拾取sticker10；LastSaveSucceeded=true。正式Save/Return/Continue后Collected=true、收集ID及bag各一份，八贴纸、同Run、死亡72。最新归档 earned-after-jump-sticker10-18.json。高处路线成立，不再将此前操作时机失败列为布局错误。其余端口/辅助全覆盖仍未全部完成。

## 2026-11-09 Play18 StickerBehind 补验中

从原右检查点反向尝试三次触原危险并自然恢复，死亡75。随后只复制Level/Trial创建原Bottom/0声明入口StickerBottomPort20261109，保留源图15房、源场景/Room/端口/JSON不变；Capture/Analyze通过并MCP刷新，正式Enter沿用本轮FW/event与八贴纸，入口不计跨房。实际Bottom/0落脚及原检查点已通过。贴纸下方原塌板实体封顶，底部直接上跳尝试仅撞底，不判布局错误；改走原115.5下蘑菇→121.5上蘑菇→115.3,101.39上层塌板成功（Counting，Remaining .6467）。从塌板中部跳过左危险墙时起跳过早、未越过危险墙，实际死亡并自然恢复，累计76，八贴纸不丢失。贴纸6仍未收集，正在从原检查点重走两蘑菇，下一次改在上塌板左缘起跳；不改已确认布局。证据forest-start-18。

## 2026-11-09 Play18 StickerBehind 贴纸6通过

原Bottom/0检查点→右侧踏台(109.47,91.39)→原下蘑菇115.5→挥旗右移接上蘑菇121.5→左移挥旗落原上塌板(115.16,101.39)→A0.15到左缘(113.849,101.39)→A+Space0.4→D+J0.07→A0.25→真实输入制动落原贴纸塌板(103.025,95.39)，健康100，贴纸6Collected/LastSaveSucceeded均true。原上塌板中部过墙失败后已自然恢复，未改布局；本次改左缘起跳成功。正式Save/Return/Continue后贴纸6Collected=true、bag及收集ID各一份，同Run、76死亡、九贴纸（1/4/5/6/7/8/10/11/12）。最新归档earned-after-sticker6-18.json；Console0。底部直接上跳撞原塌板的失败尝试不是程序缺陷。当前继续补反向端口与其他剩余项。

2026-11-09 Play18：StickerBehind Bottom/0→BounceOtherWay Top/0 原落脚(100.8,76.39)→真实普通跳/两墙跳→F回Sticker原检查点连续往返通过，crossings=2、健康100、无新增死亡、同Run九贴纸。正式Save/Return/Enter后续Falling默认测试入口只作剩余项准备，不算跨房；继续贴纸9与下部花朵。


2026-11-09 FallingMantis：正式进入原默认入口，独立准备不计跨房。真实普通跳到右侧EntryWood(165.10,176.39)；S+Space只产生普通跳，未下穿。核对输入绑定S有效，但当前实获FW无下穿能力，未额外启用。贴纸9位于其下(165.5,166)，改走原载具/左侧/下部花朵路线，不能关闭EntryWood碰撞伪造直落。当前仍76死亡九贴纸。

2026-11-09 Play18 Falling补验：默认右点→EntryWood通过，实际FW无下穿，不能据S+Space普通跳改配置。原左风触发载具原蘑菇LaunchCount1，并真实乘坐(152.676,172.517)；载具起跳后触发原左蘑菇玩家(20,10)发射，健康100；下部花朵/贴纸9仍未到达，无新增死亡。已通过本轮当前原右检查点Save/Return/Continue重试（非旧档回滚），正在尝试船上真实旗跳左移。所有新旧尝试分文件保留；不得按加载或已收集其他贴纸替代贴纸9结果。

2026-11-09 Play18 新运行问题：实际下降载具登船后挥旗准备阶段玩家位置冻结，平台继续-4下降，.14秒即ground=false，地面旗跳计数0；已记录FallingMantis-descending-carrier-flag-prepare-support-lost.json。源码确认动作拥有轴时外部合成排除Support.Velocity，而Flag准备未显式携带支撑速度。只修改WindwardFlagDefinition准备阶段跟随真实当前支撑速度，发风/回弹/时间/资格参数不改。已归档本轮76死亡九贴纸earned-before-carrier-wave-support-fix-18.json并停止Play18，显式提交MCP编译；待确认新程序集后Play19实测，尚未标修复通过。

Play19 接续说明：本轮暂停后Save已提交到旧隔离存储revision58，但Stop打断了保存后的额外导出回调；未把缺失导出当成功。已回读该最新index和slot0，核对index正文hash、文件长度/hash，再用正式ProgressFileFormat.DecodePayload及Checkpoint codec解码，重编码逐字节一致后补导出，SHA 891afe1644c14c212a18cf5d492ad014cd68386e0e84a465985afe032f31e620，76死亡九贴纸、Falling原右检查点；没有回滚旧归档。Flag准备支撑修复MCP编译新MVID f4b62f2a-0a5c-49c2-bf38-1e97e14b06af、Console0，67保护指纹不变。后续只继续这份最新实际落盘结果。

Play19 首次修复复测失败：新程序集虽加载，但准备0.14秒后玩家原Y172.517不动、船Y171.077→170.517，ground仍false；本轮证据carrier-flag-prepare-before/after-014.json，未标通过。进一步源码定位PlayerActionSession.Begin会Support.Clear，故Flag入口读Support.Source必为空。已改为从JumpWindow真实Contact.Collider解析所属有效EntityTranslationSupport2D并按实时速度随行。此次保存导出已等待实际文件存在且回到暂停后才Stop，最新earned-before-carrier-contact-fix-r2-19.json（76死亡九贴纸），显式MCP编译r2，待Play20实测。

Play20 r2准备支撑修复通过：MCP新MVID f793a108-8e84-47dd-88dd-81d5f963f38f、Console0。实际原风→蘑菇载具发射→真实登船，挥旗前玩家172.517/船171.077，.14秒后玩家171.957/船170.517，两者同步-.56，ground和HasRider均true、真实支撑未丢；随后A+Space .24实际FlagJumpCount=1、健康100。原固定地面/空中风路线也随本轮发射/登船复测成立；无额外能力/事件。证据forest-start-20/carrier-flag-prepare-r2-before.json、after-014.json、carrier-flag-r2-real-flagjump.json。下部目标仍未通过，不能把旗跳成功写成贴纸9成功，继续核对较早登船窗口。当前仍76死亡九贴纸。

Play20 后续：较早普通跳登船首次错过后死亡77并自然恢复；左缘多走A0.1后重新普通跳登船成功，玩家(152.390,174.387)，比旧F登船高约1.87米。离船左跳/F触原侧蘑菇，实际被弹回右侧；稍晚二次F未赶及左缝，原危险死亡78并自然恢复。下部花朵/贴纸9仍未通过，准备按原蘑菇输入解锁时刻更早F重试；不会改布局或授予下穿。支持修复成功与未通过的路线分开记录。

Play20 第三次下部尝试：native侧蘑菇Accepted在同物理步发生，但紧接危险伤害死亡79，已自然恢复，九贴纸保留。FallingMantis-real-side-mushroom-first-frame.json里的success仅表示原生发射事件观测成功，最终health0，不能判路线通过。后续严格同时核对最终health/ground，不只看事件布尔或暂停。下次先在载具上移至左侧踏面再起跳，避免此前从中/右侧离船水平距离不足。

Play20 下部进度：载具左缘起跳/F后实际落左平台(140.208,173.39)，沿顶危险左边下落到(135.976,164.39)健康100。下部三花实际风门禁关闭通过；右风后回地补次数，跳过第一花并换右风，第一花从右侧实际发射(15,10)，触发点(145.77,167.16)，健康100。继续向右没及时接回弹，于第二组花朵下方危险死亡80并自然恢复，九贴纸完整。第一花事件通过≠全下部路线通过。现已原路线复现到左下平台，准备第二组花朵前提早F；scope仍不改布局。

## 2026-11-09 Play20 Falling下部/贴纸9闭环通过

风预关闭下部三花→地面补F→短持跳过第一花→在其右侧换右风→第一花原生右发射(15,10)→到第二组前x152.8再按真实门禁回弹→右下贴纸9实收/自动保存成功，健康100。失败定位包含换风过早触下花向左、落危险自然恢复81；本次成功全过程不再死亡。详见Falling-r6-first-flower-higher-right、Falling-r6-middle-later-recoil、Falling-r6-final-real-state。贴纸后前三跳未越过EntryWood安全高度，实测落回底部，无死亡；第四次真实反墙跳爬上原EntryWood，再跳回原右检查点(160.253,174.39)，完整物理闭环通过；未用存档代替回程。随后正式Save/Return/Continue验证贴纸9 Collected=true、bag及收集ID各一份，十贴纸、同Run、累计81死亡。最新归档earned-after-falling-sticker9-20.json。下部风门禁路线通过不代表已逐一穷举每朵花所有分区发射。

## 2026-11-09 Play20 FirstStep F范围补验通过

同Run正式进入原FirstStep测试入口，实际allowed仅F，owned真实FW/event保留但W已被方案限制；没有重授或手动降改能力。右点→中央柱→左柱→原左检查点实走通过，随后左检查点三次实际F→左柱/中央柱/右检查点连续主路通过，健康100无死亡。Right/1到Broken Left/0物理crossing1并在原到达台/检查点(13.985,-8.61)稳定接地；首个驾驶断言错把目标写为x>14.5，碰下一原生台阶而超时，保留失败并独立核对到达证据，不改台阶。真实返回First Right/1，crossings2、健康100，无会话替换，双向通过。FirstStep状态由partial更新主路+连接通过；不代表所有秘密/危险分支穷举。最新归档earned-after-firststep-F-loop-20.json，同Run81死亡十贴纸。

端口标签更正（冻结图核对）：FirstStep Right/1 唯一连接实际为 BrokenRoad Left/2，不是此前新日志文件名所写Left/0。物理房间crossing与稳定到达/返回证据有效，原错误命名文件保留，权威更正见FirstStep-Right1-BrokenRoad-Left2-corrected-roundtrip.json；room-results已改实际Left/2。后续一律从当前冻结Graph读取口键，不能按房间名猜端口。

2026-11-09 下一项恢复Flying默认→Top3：First/ Broken实际接口Left2的更正已存，First房内F主路及唯一端口双向完成。当前同Play20正式Save/Return/Enter既有Flying默认入口，准备不算跨房，沿用81死亡十贴纸/真实FW-event，不重复启动Play、不导入旧档，重新补默认点到Top3关内可达；Top3/LonelyBottom1局部双向既有通过仍与此分列。

2026-11-09 Flying默认Top3补验仍未通过：同Play从默认左点实走小高台→塌板/下木→岛台，探查横梁/上层夹层；当时载具位于上方，正常跳先碰载具，之后右风驱开，横梁候选仍未成立。具体高度与危险区记录Flying-default-right-beam-obstruction-observed.json；未把失败推断为严格不可达证明，也未改已确认布局。Top3/LonelyBottom1局部双向通过保留，默认到Top支线仍单列pending。先续做其他独立未验项。

序章入口静态核对：四房正式Profile均空，既有Adjacent_Locked实际Powers开启wall-slide/wall-jump、flag-wave关闭（LegacyDiagnostic），不是None。后续沿用原装配做物理诊断，不新授W/F、不修改源Legacy或正式路线；诊断通过不等于正式新手无能力路线资格通过。当前已实获FW/event保留到同Run，测试装配F关闭。

## 2026-11-09 Play20 接续：序章原装 W 诊断，89 死亡 / 11 拾取

保持原 Play20 与同 Run e0eb80d3608d45d69eb8e62eebe3c535，未重复启动或恢复旧档。FirstStep 原 F 全房路线、Right/1 ↔ BrokenRoad Left/2 连续往返已通过（以 corrected-roundtrip.json 为准；早期文件名 Left0 错误保留并已纠正）。Flying 默认入口→Top/3 仍未通过，不能用已通过的 Top3 局部入口往返代替。

原序章四房无正式 Profile，运行时原装 W 开启、F 锁定；本次只作 Legacy W 诊断，不认定新档 None 或正式采用通过。A 全房→B 已实走；B 两处深坑、高墙与 B→C 已实走，生命100。早期按键时机失败保留，不改场景。出口高墙用连续 D 普通跳→释放 Space .06→D+Space 竖直墙跳通过（PrologueB-exit-wall-original-W-r4.json），不是布局修补。C 第一长缺口普通跳尝试失败，已自然恢复；仍待侧壁起跳及 C→D 验证，不能判不可达。序章累计8次正常死亡，进度死亡81→89。

随后使用正式 Save→Return→Enter 独立进入 D，明确不计 C→D 联通。D 原装 W 下层路线到 (134.35,-6.11) 与贴纸13实际收集通过，Collected=true、LastSaveSucceeded=true；保存→返回→继续后 Collected=true，bag/pickupId各一，原10森林贴纸全部保留（PrologueD-sticker13-reload-verified.json）。上层、反向与完整C-D仍未验。

当前 Play20 暂停 D 原存档点 (106.5,-3.11)，接地健康100，Console0错误。新归档 earned-after-prologue-sticker13-20.bin/json 已确认文件存在且回暂停；current-state.json 已更新。重新核对33源场景+33Room+冻结JSON共67指纹，changed=[]（forest-start-20/protected-layout-after.json）。设计JSON和已确认布局未改，未新增网页发布。

剩余：Flying默认→Top3、森林未覆盖辅助/反向连接逐边证据、序章C/D上层/反向/正式能力方案、山顶原Legacy与正式章际/结局路线。隔离山顶FW候选10房9前向已通过不等于原Legacy通过。全量可通关性/连通性尚未收口。

## 2026-11-09 Play20 优先补 Flying 默认→Top3（进行中）
先核对仍是原暂停Play20，RunId不变，89死亡/11拾取、真实FW和事件保留；未Start/导入旧归档。正式Save/Return/Enter切Flying默认入口。多次真实失败与自然恢复保留，未改布局/参数。轨迹发现死亡恢复不重置仍运行载具，固定时长无法保证登乘；采用最新进度Save→Return→Continue重置本关机关，未恢复历史档。
关键新证据：Flying-priority-r27-height-timed-board.json，按真实载具Y<84时发风、短跳，HasRider/ground真实成立并随载具Up蘑菇升到(165.575,86.668)，health100；随后Flying-priority-r27-rider-jump-right-bank.json正常起跳到(171.295,91.39)接地健康100。这一默认→右岸段连续无死亡，证据链r27 pillar/wood/island。右岸向上层左侧绕行未通过，落到危险区死亡，不将右岸通过或独立Top入口作为Top3全路线通过。正在复测提前F回弹和原有两侧墙跳，其他未验连接未冒进标通过。源JSON/布局未改。

### 辅助接缝补验计划 r40
仅新增 Passability20261107/Forest/ContinuationEntries/CrossroadRight3Review20261109 的 Level/Trial 独立诊断入口，引用现有15节点FW图，声明源端口Right/3；沿用本轮真实FW/event。原Room/Scene/Graph/JSON不改。通过正式Capture后进入，以真实D/A按键验证Crossroad Right/3 ↔ PlatformlessJump Left/0的实际落脚和返回；不把独立入口当作Crossroad默认点内部路线通过。官方guard失败则不写入。

### r40/r41 接口实测
r40驱动目标RoomId误写占位符，2秒持续D跨口后走下接近带触险；已纠正驱动，不当产品缺陷/通过。原始失败和自然恢复保留。r41正确目标下Crossroad Right3→Platformless Left0在(257.295,166.39)健康接地，再连续A返回Crossroad(253.755,166.39)，health100，同一会话crossings增加2，无新增死亡；独立源端口准备不代替Crossroad默认内部路线。
下一项仅创建CrossroadLeft6Review20261109独立Level/Trial入口复用冻结FW图，源场景/图/JSON不变，补Left6↔Travel Right3局部真实往返。

r42 Crossroad Left6↔Travel Right3独立源端口实测连续往返通过：(210.920,142.39) Travel接地→(214.060,142.39) Crossroad接地，health100、crossings2、无死亡。实际端口键以冻结图为准，不按旧“上下”文字猜槽。证据Crossroad-Left6-Travel-Right3-forward-r42.json、Travel-Right3-Crossroad-Left6-return-r42.json。
下一项StandBottom3Review20261109仅克隆Level/Trial，引用FirstStep既有19节点冻结图，声明StandOnMantis Bottom/3，沿用本轮真实FW/event。验证对应MushroomForest Top/3，保护Room/Scene/Graph/JSON；Capture失败保留诊断，不关闭预检。

## 2026-11-09 Play20 r36-r43 最新补验
- C Right/1↔D Left/1 已连续真实往返，health100/crossings2/no deaths；PrologueC-D-local-roundtrip-verified-r36.json。只证明接口，不证明C默认内部长缺口。C侧墙纵跳转换r35及向外长按r38/r39仍失败，正常恢复；不擅自加F或改地形。
- D上层从原默认经左高阶/中央悬柱/右上远岸(140.349,3.89)，再经中央悬柱实走回默认(106.365,-3.11)，全程health100/no deaths；PrologueD-upper-full-loop-verified-r37.json及分段r37。原Legacy W装配，无正式Profile/结局采用资格；下层贴纸13既有收集/保存继续证据仍保留。
- 森林新增两条辅助接口局部往返通过：r41 Right3↔Platformless Left0，r42 Left6↔Travel Right3。首次r40驱动目标ID占位符错误导致继续走下接近带死亡，已纠正并保留失败，非产品缺陷。新资产仅两套独立Level/Trial，沿用原FW图和本轮真实FW/event。
- StandBottom3Review20261109仅生成Trial草稿，Capture因FW中段入口缺少静态事件路径而拒绝全19节点图的前序3房可达性，Level.asset不存在、未启动。StandBottom3Review-r43-preflight-rejected.json保留错误，未改authoringReview/allowIncompleteInterfaceReview、未关闭Analyze、未补发事件。原Mushroom依赖Jump解锁房，不通过删依赖规避。
- 本轮没有产品C#修改，未发现需在固定布局约束内修复的新产品缺陷；所有新脚本为临时内存按键驱动/证据。原Preview/载具/底部死亡修复不再重复修改。本轮始终原Play20，同Run，未Start或导入旧档，所有失败正常恢复。

最新完整回执：[r21-r43补验](verification-continuation-20261109-r43.md)。Play20当前Crossroad Left6暂停健康100，107死亡/11贴纸保存回读；23/33为实际输入覆盖而非全部通过，已修正BrokenRoad/JumpMushroom旧布尔标记。

## 2026-11-09 r44-r49 接续与用户延期决定
先核对仍为原暂停Play20，同Run，107死亡/11拾取。原会话保持，不Start/导入旧档；正式Save/Return/Enter Flying。r44重新过默认小柱/木台/安全岛，载具登乘晚于Up时机，未取得bank通过（后续短跳同样未通过、健康仍100）。r45提前登乘，HasRider+ground随真实Up到(164.059,86.278)通过；尝试载具左跳/挥旗接上层失败并自然恢复，本轮Flying新增1次死亡。
用户明确回复“可以先记录，然后测试别的，我们最后统一处理”：Flying右岸→Top3延期统一处理，后续本轮不再追加尝试。此项仍未通过，不视为布局不可达证明，不改设计JSON/布局。
序章C r46晚起跳失败；r47实际0.1秒Coyote内按键（请求时剩余.08）已到中柱右壁，但松键/再跳前触险；r48/r49请求时Coyote剩余.04，实际普通跳+中柱壁跳触发，仍未完成越顶落柱。双壁跳时序尝试失败，均自然恢复。不是全通证据，未改手感/加F/改布局。接下来从已有JumpMushroom正式入口实际进入MushroomForest，保留预检；StandBottom3草稿不使用。

### r50 Jump正式相邻入口计划
现有ContinuationEntries/JumpMushroom为Profile但includeNeighbors=false，正式关闭所有跨房门；旧Adjacent_Ready为LegacyDiagnostic，不用于本次Profile门禁验收。仅克隆现有Profile Jump Level/Trial到JumpMushroomAdjacentReview20261109，保留原startRoom/default、PlayerConfig、Graph、Profile和所有事件规则，只改includeNeighbors=true；从Jump原起点执行完整Capture/Analyze，成功才保存资产。实际FW/event沿用本轮已真实取得进度，不新增授予或改authoringReview/allowIncompleteInterfaceReview。原Room/Scene/Graph/JSON不改。这是同一正式起点的相邻试玩入口，不是Mushroom/Stand中段绕过预检。

# 2026-11-09 r44–r65 实际输入验证接续

同一 Play20、同 Run e0eb80d3608d45d69eb8e62eebe3c535；未重复启动、未导入历史存档。使用真实按键、原能力与事件门禁。保存/返回/进入或继续只用于独立复测准备，不计为关间步行证据。

| 范围 | 本轮结果 | 证据（forest-start-20） |
|---|---|---|
| FlyingMantis 右岸→Top/3 | 未通过，按用户“可以先记录，然后测试别的，我们最后统一处理”暂缓 | r44/r45；r45 提前短跳已实际登上载具，后续左跳失败 |
| 序章 C 内部长缺口 | 未通过；真实 W、F 被房间锁定；实际土狼时间 0.1 秒。已触及中柱并做出蹬墙，尚未稳定登顶 | PrologueC-r46 至 r49 |
| JumpMushroom 正式入口→MushroomForest Left/4 | 通过，实际跨越 Right/2 | JumpMushroom-r52-real-over-thorn-pillar.json；JumpMushroom-r52-Right2-MushroomForest-Left4.json |
| MushroomForest 下层→右侧检查点→上层长平台 | 通过真实 FW/原生蘑菇链 | MushroomForest-r56-* |
| MushroomForest 顶层平台 | 通过原墙面蹬墙登台 | MushroomForest-r60b-left-lip-wall-jump.json |
| MushroomForest Top/3→StandOnMantis Bottom/3 | 通过，并在 Stand 内稳定落地 (82.015,55.39) | MushroomForest-r61-*、r62b-*、r63-Top3-left-wall-follow.json |
| StandOnMantis Bottom/3→MushroomForest Top/3 | 通过原回落缺口，随后稳定落地回上平台 | StandOnMantis-r64-bottom-gap-return-Mushroom-Top3.json；MushroomForest-r65-return-safe-top-platform.json |

接口标号依据 Forest_Graph.asset Top/3↔Bottom/3；运行时碰撞对象仍有旧名 Port_Bottom_1，不能用对象旧名替代图端口身份。

Jump 原 Profile 入口 includeNeighbors=false，只能单房。新增隔离 JumpMushroomAdjacentReview20261109 Level/Trial，复用原默认出生、Profile、图、配置；仅启用相邻加载。先通过严格 Capture/Analyze，再创建资源，未启用 authoringReview / incomplete-interface 放行。未修改原正式路线。

Jump 中央柱危险触发器原为 3.25×7.75，与设计快照一致。站上柱顶会死亡；通过方法是蘑菇弹射后实际挥旗越过整段危险柱到右岸。未缩小危险区。
MushroomForest 现有 F 含按住 Space 的回弹尾段慢落；第二蘑菇上升更高后再挥旗，才能到第三蘑菇。没有改能力参数。r53–r55、r57–r59、r62b 的失败/限时记录全部保留，不标成独立成功；成功接续 r63 有实际跨房与稳定落地。
本轮未修产品代码，未改设计 JSON/已确认布局；67 个保护文件 SHA256 对比 changed=[]。未新发布网页。

最新状态：原 Play20 暂停，MushroomForest 上层平台约 (81.57,46.39)，健康100，非死亡/恢复中，跨房2次。真实 FW 与 forest.unlock.wall-tech.v1 保留。累计117死亡、11贴纸。SaveAsync→ReadAsync 已成功，当前 Run 导出 earned-after-mushroom-top3-roundtrip-20-r65.bin 与同名证据 JSON。current-state.json 为最新暂停状态；状态标题沿用旧候选名称，当前 LevelId 应以保存回读 JSON 为准。

仍未全验收：Flying 上层与 C 内部长缺口待统一处理；其余未验分支/反向接口、原 Legacy/正式整章与结局仍按既有清单继续。23/33 是实际输入覆盖，不代表33关全部通关。山顶隔离 FW 候选主线10房/9前向连接的历史通过不等于正式路线采用。

## 2026-11-09 r66–r73 其余反向路线补验
继续原 Play20、同 Run，未 Start/Stop 或导入旧档。Flying 上层与序章 C 长缺口按用户要求留到最后。
- r66 上层→中层长平台、r67→右岸均健康通过；r68 直接向左下落在原危险区死亡，原记录保留。完整自然恢复至右侧检查点后，r69 用真实 F 回弹及按住 Space 的慢落尾段到达下层原检查点 (65.34,10.39)，健康100。r70 MushroomForest Left/4→JumpMushroom Right/2 跨房后落稳 (53.15,15.39)，补齐此前 r52 前向路线的反向证据。
- r71 WindAboveMantis Left/2→Crossroad Right/2 实走落稳 (252.61,176.39)；r72 返回已跨房但在原台阶前限时结束，不独立标通过；r73 正常跳越台阶落稳 (260.45,178.39)，两段接续完成返回。均健康100，FW/event门禁未更改。
- WindAboveLeft2Review20261109 为隔离独立接缝测试入口，复用现有 FW 分支图与配置；严格 Capture/Analyze 通过后才创建，authoringReview=false、allowIncompleteInterfaceReview=false。Save/Return/Enter 只作测试准备，不作为关内整条路线通过。
- 正在补验 EndOfForest 西侧通道反向；EndWestReview20261109 同样严格预检通过。原场景、Room、设计 JSON 和正式路线不改。

## 2026-11-09 r74–r80 通道与上下接缝
- r74 End西口普通步行限时未完成，健康保留；r75正常跳跃穿过opening-west-passage→WindAbove opening-east-passage，(290.95,184.39)健康接地。r76步行返回受原台阶阻挡，r77正常跳跃后回End(298.85,184.39)健康接地。接缝往返通过，未改碰撞。
- r78 使用既有 FwBranchContinuation 正式入口进入Crossroad默认点（不计跨房），实际走原x242附近回落缺口，经Bottom/3进入Rest Top/3，落稳(242.56,117.39)。r79沿原木台墙跳，限时结束时已站上第二木台(240.015,124.39)，未按其较低目标条件标通过；r80接续原墙跳+F回弹，返回Crossroad(236.52,128.39)健康接地。上下往返成立。
- r81 新建四个独立局部入口（BounceLeft2、FlyingLeft0、DandelionLeft0、RestBottom0），均复用既有15房FW分支图、严格Capture/Analyze后创建，无authoringReview/incomplete放行。只验相应局部反向及回接，不代表从默认点完整走到该端口。

## 2026-11-09 r81–r86 局部反向接缝续验
- Bounce Left/2→Stand Right/1 已实际跨房，r81停在原台阶(96.015,63.39)；r82正常跳越落稳Stand(92.15,66.39)，r83返回Bounce(98.79,63.39)健康接地，接续往返通过。
- r84 Flying Left/0→StickerBehind Right/1 实走落稳(132.08,92.39)，r85反向接回Flying(144.99,94.39)，健康100。只计左口局部往返，Flying上层仍暂缓。
- r86 Dandelion Left/0→Flying Right/0 已实际跨房；结束采样碰到原侧蘑菇自动弹射，正在补稳定落地，不以结束瞬间ground状态当作完整稳定返回。保持失败与中间轨迹。

## 2026-11-09 r87–r96 继续收口
- r87 Flying右岸实际接地高度93.39，旧测试条件91–92不匹配而限时结束；r88按真实站立高度连续稳定复核通过。r89从Flying Right/0返回Dandelion Left/0落稳(185.44,96.89)，这组局部往返通过。
- r90 Rest Bottom/0经原左侧缺口进入Dandelion Top/4，落稳(216.95,85.89)，健康100。此前前向证据保留，本轮新增反向。
- r91 Jump Bottom/0反向未通过：端口bottomExitGapOffset=2，但对应偏移处原生踏板forest/tilemap-199283987/spawn--15,-10,0等仍支撑，实走至(18.43,15.39)无法回落、crossings=0。Jump-r91-declared-gap-obstruction.json保留实际支撑碰撞；禁止凭图双向声明计通过。未移除踏板或修改布局，待统一处理。
- r92 C Left/1→B Right/0健康落稳(57.72,-3.11)；r93反向回接C健康着地，局部往返通过，C内部长缺口未参与。r94 B原web左口→A原web右口落稳(15.32,-10.11)，r95回B(26.32,-9.11)，健康100。仅原装Legacy W诊断，不扩大为正式Profile/章节流程采用。
- 山顶隔离FW候选的9条反向局部入口均严格Capture/Analyze通过后创建，位于SummitFwCandidate/ReverseReviews20261109/R1–R9，不修改原Legacy/正式路线/场景。当前R1 WallAndJump→MoveWithCloud、R2 FromWallToCloud→WallAndJump反向健康落地通过，其余继续。

# 2026-11-09 r66–r97 未验连接与反向补验

继续原 Play20，同 Run e0eb80d3608d45d69eb8e62eebe3c535；开始前实际核对暂停状态，与 r65 保存一致。没有 Start/Stop，没有导入历史归档。仅使用真实键盘输入、现有 FW/房间能力和真实事件 forest.unlock.wall-tech.v1。序章使用原装 Legacy W（无 F），不扩大为正式 Profile 采用。

## 本轮新增通过

共 19 条反向接口获得实际输入、跨房及健康落地证据；逐条 JSON 为 reverse-connections-20261109-r97.json，19条全部健康100。

| 范围 | 新增反向通过 | 返回与证据限制 |
|---|---|---|
| MushroomForest → JumpMushroom | Left/4→Right/2 | 从上层经原中层、右岸、下层实走返回。r68直接下落死亡一次，正常完整恢复后，r69实用F慢落尾段回下层，r70跨房落稳；前向r52保留。 |
| WindAboveMantis → Crossroad | Left/2→Right/2 | r71反向，r72/r73接续返回并越过入口台阶。 |
| EndOfForest → WindAboveMantis | 西通道→东通道 | r74普通走未完成；r75正常跳跃反向落稳；r76步行受台阶阻挡，r77跳跃返回End落稳。 |
| Crossroad → Rest | Bottom/3→Top/3 | r78原缺口向下落稳；r79墙跳至第二木台，r80墙跳+F回弹回Crossroad。 |
| Bounce → StandOnMantis | Left/2→Right/1 | r81跨房，r82越台阶落稳；r83回Bounce落稳。 |
| FlyingMantis → StickerBehind | Left/0→Right/1 | r84反向、r85返回落稳；不涉及Flying上层。 |
| Dandelion → FlyingMantis | Left/0→Right/0 | r86跨房碰原侧蘑菇弹射；r87高度目标不匹配限时，r88实际93.39高度稳定落地；r89返回Dandelion落稳。 |
| Rest → Dandelion | Bottom/0→Top/4 | r90沿原左缺口回落，落稳(216.95,85.89)。只新增反向，前向沿用历史。 |
| 序章 C → B | Left/1→Right/0 | r92反向、r93回接；C内部长缺口未参与。 |
| 序章 B → A | 原web左口→原web右口 | r94反向、r95回接。 |
| 山顶隔离 FW 候选 | 九条相邻接口反向全部通过 | R1–R7及R9侧向实走；R8 VeryClose Bottom/0经原缺口回NearTop Top/4，健康落地。只证明局部接口反向，不代表从章末连续倒走所有房间，也不替代云到期等辅助机制验收。 |

山顶候选 R1–R9 对应：WallAndJump→MoveWithCloud、FromWallToCloud→WallAndJump、TwoCloud→FromWallToCloud、FollowCloud→TwoCloud、JumpToOtherSide→FollowCloud、FollowCloudToOtherSide→JumpToOtherSide、NearTop→FollowCloudToOtherSide、VeryClose→NearTop、Top→VeryClose。
原10房Legacy及正式路线未采用或修改，原主线10房/9前向通过结论保留。

## 新发现的未通过项

JumpMushroom Bottom/0→BrokenRoad Top/0 **未通过**。端口声明bottomExitGapOffset=2，但对应右偏移处仍有原生踏板支撑：forest/tilemap-199283987/spawn--15,-10,0 等。r91真实步行至(18.43,15.39)仍接地、crossings=0。Jump-r91-declared-gap-obstruction.json保存支撑碰撞。此证据说明当前尝试未实现回落，不是整个房间严格不可达证明。没有禁用碰撞、穿透、强制移动、添加能力或删除平台。此项单列待处理，不能仅凭图bidirectional=1判通过。

Flying右岸→Top/3、序章C内部长缺口继续按用户要求保留最后统一处理，本轮未重新尝试。

## 测试准备与保护

新增的均为隔离测试Level/Trial入口：森林WindAboveLeft2、EndWest、BounceLeft2、FlyingLeft0、DandelionLeft0、RestBottom0、JumpBottom0；山顶ReverseReviews R1–R9。沿用原图/配置/身份，先严格Capture/Analyze再创建，authoringReview=false且allowIncompleteInterfaceReview=false。正式Save→Return→Enter只作为独立测试准备，不算自然通行，不授予事件、不恢复旧档。

产品C#、设计JSON、已确认布局和正式路线未改。67个保护文件SHA256复核changed=[]；新资产通过Unity MCP刷新，未改C#，无需脚本重编译。最终Console错误0。失败与限时中间段不覆盖、不冒记为独立成功。

## 最新保存及接续

原Play20暂停于VeryClose右岸(342.964,92.640)，接地、速度0、健康100，无死亡/恢复进行中。当前独立LevelId windward-passability-summit-fw-reverse-9-20261109。累计118死亡（本轮新增1），11贴纸、实际FW与事件保留。SaveAsync→ReadAsync完成并导出earned-after-reverse-connections-20-r97.bin；2194字节，SHA256 bbece24682d774f2246d1387928c931eb36b18d8cc7287c1f7354943547ed462，实文件哈希匹配。current-state.json为最新现场。

仍不能宣称33关全验收：上述三项未通过/暂缓，原Legacy/正式路线采用、正式整章与章际/结局保存闭环及未覆盖辅助机制仍保留。23/33仅来源房实际输入覆盖，隔离山顶候选另计。本轮无妙搭发布。

# JumpMushroom Bottom/0 回落原因核对 · 2026-11-09 r98–r102

结论：属于**双向底口配置与已确认原生阶梯的整合冲突**。缺口生成公式正确，已确认设计内容和Unity保存/运行内容一致；不能靠刷新、重建生成平台或重复加载解决。本轮未改产品代码、设计JSON、关卡布局、端口配置、Graph或能力；未标记“已修复”。

## 核对链

1. 开始实际核对原Play20仍暂停VeryClose(342.964,92.640)，同Run、118死亡/11贴纸，与r97一致；未Start/Stop、未导入旧档。
2. JumpMushroom使用已确认r4。approval.json列出的build.py、room.png、comparison.png、seam-mapping.json、seam.png五个SHA256均匹配。r4构建脚本仅移除右侧x>=32的平台，入口阶梯保留。
3. 写回目标batch-writeback-20261107/JumpMushroom-target-local.json明确包含四块原生单向踏板，全部启用、碰撞1×0.3、offset.y=.35、usedByEffector=true。台阶cell为(-17,-11)、(-16,-11)、(-15,-10)、(-14,-10)，不是本轮生成物。
4. 当前整房坐标与目标一致：原目标框(21,22)映射到(12.5,12.5)，位移(-8.5,-9.5)一次；右侧两板原位置(26.5,23.5)/(27.5,23.5)对应当前(18,14)/(19,14)，碰撞中心为(18,14.35)/(19,14.35)，顶面14.5。没有重复位移或运行加载复原错误。
5. Bottom/0的Aperture为X=[15.5,19.5]，bottomExitGapOffset=2；角色宽1，因此生成器预留回落缝X=[17.5,18.75]，宽1.25。Regions仅生成左侧BeforeGap=[15.5,17.5]与右侧Landing=[18.75,19.5]，不会在缝内补平台。MissingRegions又主动保留originalLandingSupports占用，不会删除原阶梯。
6. 原生两板的碰撞X=[17.5,18.5]、[18.5,19.5]，覆盖整个名义缺口。缺口在生成层存在，但被保留的关卡内容挡住。证据Jump-r98-source-and-generated-supports.json、Jump-r98-confirmed-source-supports.json、Jump-r102-cause-verdict.json。

## 为什么此前预检没拦住

此前严格Capture/Analyze证明了图与能力路由配置合法，不等于全部实际回落通道净空通过。Capture本身没有逐段读取原场景碰撞来验证这条下行缝。Placement的IsPermittedLanding另外允许已登记的原生单向薄支撑；这也不能代替独立的出口净空检查。应将“路由预检通过”与“实际接口可返回”分开记账，本项仍失败，不能因bidirectional=1计通过。

## Unity MCP实走复核

从当前Run执行正式Save→Return→Enter已有JumpBottom0Review独立入口，只作测试准备；没有历史归档恢复。
- r99实际D/A走向名义缝：限时结束仍接地，(17.984,15.39)，crossings=0，健康100。
- r100 D短按/中立定位未发生横向移动；bodyX=[17.484,18.484]并非完全位于名义缝内，文件已明确bodyFullyInsideGap=false，不能当“精确居中已验证”。
- r101持续D尝试进一步定位仍停在同点，健康100，无回落或跨房。保留原始输入与限时失败。
这些实走确认该接缝当前未通；静态碰撞覆盖足以说明名义缝被占用，但没有把局部测试扩大为所有可能路线严格不可达。

## 本轮处理与边界

修正了验收记录中的问题分类和测试范围，没有修改设计来迁就测试。在保持现有实体/碰撞布局和真实能力的条件下，没有能让本名义缺口通行的生成层修复：
- 删除/停用/裁切原板碰撞，会改变已确认玩法布局；
- 移动或扩宽接口/新增回落口，会改变已确认接口；
- 增加下穿能力或强制角色穿过单向板，会改变能力条件。
这些均未执行，留待统一设计处理。Fly上层与C长缺口没有重试。代码未改，因此未触发脚本编译；Console当前错误0，67保护文件指纹changed=[]。没有发布网页。

## 最新现场与存档

原Play20暂停JumpMushroom底口阶梯(17.984,15.39)，接地、速度0、健康100，无死亡/恢复进行中。LevelId windward-passability-jump-bottom0-review-20261109；同Run e0eb80d3608d45d69eb8e62eebe3c535。118死亡、11贴纸、实获FW/event保留，本轮死亡0。
SaveAsync→ReadAsync成功；导出earned-after-jump-bottom-cause-review-20-r102.bin，2192字节，SHA256 f849602ee05a0ee5c6401bc54e2a46ea06951163105dca9d8d365359d3ee7cd5，实文件匹配。最新现场见current-state.json，不应重复启动或恢复旧档。

# 先完成测试、后集中修复 · 2026-11-09 用户决定

用户决定：“可以先记录，完成所有关卡的连通性和通过性测试后我们再来处理这些问题然后复测。”

执行顺序：
1. 先逐项完成尚未覆盖的关卡通行、连接方向及必要分支测试；通过、失败、未测、被阻断分别记录，不能把失败或独立入口准备算成通过。
2. 测试期间新发现的问题继续补入清单并保存真实输入、能力/event门禁、现场、死亡恢复和存档证据；当前阶段先记录，不插入布局/能力/拓扑修补。
3. 完成测试覆盖盘点后统一复核问题、形成处理方案；涉及设计JSON/已确认布局或能力变更的方案继续遵守现有保护边界，不因这条排序决定自动获得修改授权。
4. 集中修复后逐项复测原失败路径，并对相关正反向连接、检查点恢复、收集保存做针对性回归。
“首轮测试覆盖完成”不等于“全部通过”；失败项修复复测完成前，不能宣称全项目验收通过。

## 已确认暂存的问题

| 编号 | 项目 | 当前证据与状态 |
|---|---|---|
| P01 | FlyingMantis 默认入口/右岸→Top/3完整路线 | 未通过；Top/3↔LonelySticker Bottom/1局部已通过，不能代替默认完整路线。保留r44/r45等尝试；最后集中处理。 |
| P02 | 序章C内部长缺口 | 原装Legacy W实测未通过，实际触及中柱并蹬墙，尚未稳定登顶。C↔B/C↔D局部通过不能代替关内路线；最后集中处理。 |
| P03 | JumpMushroom Bottom/0→BrokenRoad Top/0回落 | 未通过；生成缺口X[17.5,18.75]正确，被已确认原生阶梯覆盖，属双向底口配置与保留布局冲突；设计JSON/Unity一致，无重复位移。详见jump-bottom-cause-review-20261109-r102.md。先保留，不改布局。 |

FollowCloud云下直接再登乘、部分云到期/危险恢复及其他未覆盖辅助路线，仍是待测/未完成证据项目，不自动判成产品缺陷或不可达。

## 继续测试时的范围约束

- 原Play20、同Run e0eb80d3608d45d69eb8e62eebe3c535；先核对当前暂停/死亡恢复和已启动操作，不重复Start，不导入旧档。
- 真实按键、真实FW/原房能力和事件门禁，不瞬移、不改物理、不补发能力或事件，不绕过预检。
- 设计JSON、已确认布局、原Legacy和正式路线保持。
- 山顶隔离FW候选10房主线/9前向以及9条局部反向的通过，另记于候选；不当作原10房Legacy正式采用或整章流程通过。
- 对33个来源房逐项列出证据和剩余范围；23/33的实际输入覆盖不等于全关通过。正式章际/结局保存闭环需单独记录现有绑定与可测性。

本次仅核对现场并记录排序决定，没有操作角色、切换关卡、触发编译或发布。现场仍为r102：原Play20暂停Jump底口(17.984,15.39)，健康100、接地、速度0、118死亡/11贴纸。最新归档仍为earned-after-jump-bottom-cause-review-20-r102.bin，不恢复该归档。

## 2026-11-09 r103–r115 补云寿命/恢复覆盖，暂不修复
先核对r102原Play20暂停Jump底口、健康100、118死亡/11贴纸；没有重复启动/导入旧档。使用原Run正式Save/Return/Enter作为独立测试准备，不计跨房。资源/布局/能力未改。
- MoveWithCloud隔离FW候选：r103原云真实登乘，r104真实D+J发风启动并HasRider成立；r105启动后约4秒CloudExpired=true、两实体碰撞enabled=false、角色失去支撑。r106不干预自然下落死亡，作为预期危险后果证据，原success=false/actual death保留。r107完整正常恢复后健康100、CloudStarted/Expired/Returning=false、原位(-8.75,-6.38)；r108真实再次登云成功。新增寿命→失撑→死亡恢复→继续登乘覆盖，本房不是新增缺陷。
- TwoCloud：r109第一云登乘，r110发风启动；r111新跳追云时序失败，角色到期前死亡，不能归因布局；完整自然恢复。r112再登云，r113按既有成功时序D+J持续并在.12后按Space（保留J），真实FlagJumpCount>0、CloudStarted/HasRider/ground成立；r114乘云至右墙通过，r115正在接原墙跳/F到第二云。发现问题先记录，未插入修补。

## 2026-11-09 r116–r123 TwoCloud第二云寿命/恢复
r115实际墙跳/F登第二云；开始前第二云CloudStarted=false/Expired=false、HasRider=true。r116真实D+J→保持J按Space，FlagJumpCount由1增加至2，启动并再次承载通过。r117自然CloudExpired=true，两实体碰撞关闭，失撑；r118中立等待自然落入危险区死亡（原failure=actual death保留，为预期危险后果）。r119完整正常恢复，健康100、两云均回原位、CloudStarted/Expired/Returning均false、碰撞全部恢复。
为确认恢复后可继续，r120第一云登乘、r121真实旗跳启动再登、r122乘至墙通过；r123正在实际再登第二云。到此同Run累计121死亡（本轮新增3：Move云到期、Two第一次追云输入失败、第二云到期），11贴纸保留。未改设计/布局/能力/云帧数，未触发旧档恢复。

## 2026-11-09 r124–r143 森林返回与原装章际测试
- r123第二云恢复后实际再次登乘成功。
- r124 Travel原右入口乘原螳螂、r125原蘑菇弹射接左壁、r126墙跳左高台均连续健康通过。r127走原起跳边；r128真实跳/F/Space慢落返回尝试先碰上部右壁，之后落进原右下危险区死亡。记录“左高台返回尝试未通过”，不推断严格不可达，不修补。完整正常恢复，原右检查点健康100，累计122死亡/11贴纸。
- r129新增隔离CrossroadLeft5Review，仅换既有FW分支测试入口，严格Capture/Analyze后创建，未改源图/Room/Scene；r129 Crossroad Left/5→Travel Right/2、r130返回健康落稳，局部双向通过。
- 对旧Top0证据逐条核对：forest-start-14/frames.jsonl中16.0446s左井上行crossing1、17.3779s左井回落crossing2、20.8779s再上行crossing3、21.9779s回落crossing4、23.5446s上行crossing5均有实际轨迹。失败文件不能孤立覆盖后续成功。Travel旧上口375.6317s/377.5650s亦有双向轨迹，本轮r129/r130已另补明确证据。
- AdoptedStickerCatalog实际采用11个pickupId，当前全部已收集并有保存/继续证据；编号2/3并无该采用目录中的独立拾取点，不因编号跳号误报遗漏。
- 静态/内存只读预检确认原ThreeThemeRoute及Prologue/Forest/Summit三个ExitLocal均存在、CreateEntry预检可通过（LegacyDiagnostic），不能将“候选未绑定”误说成“原路线不可测”。
- r132正式进入原PrologueExitLocal，r133–r136只用原普通移动/跳跃走到D右高岸；r137实际触发后自动进入ForestChapter并在FirstStep原入口健康落地；r138以最新当前进度正常Save→Return→Continue核验到达后续玩，同Run。仅局部原装章际转场，不代表从A连续完成整章或正式Profile采用。
- ChapterExit的EditorJsonUtility输出content.instanceID=0不足以判空。r136直接读取真实字段已绑定D内容，实际转场成功，未将此误判写为缺陷。
- r139进入原ForestExitLocal，r140原左阶、r141第一缺口、r142第二起跳边健康通过；r143第二缺口正在完成。全程不改设计JSON/布局/能力，不修旧问题；原Play20保持。

## 2026-11-09 r144–r155 原装章际/结局核验与当前范围
森林ExitLocal实际两缺口/r143落右岸；r144触发自动加载山顶，但内存测试驱动读取新角色未初始化Context而NullReference，过早r145保存返回也报return failed。未修产品、不重启、不恢复旧档，仅让原转场完成。r148直接核对Level=SummitChapter、IsTransitioning=false、时间缩放1、Ready=true，r149稳定后正常Save/Return/Continue通过。原r144失败及r145异常保留，不能独立标成功；组合实际触发+目的提交+续玩证据成立。短暂content序列化instanceID=0不是空引用缺陷。
r150进入原SummitExitLocal，r151原台阶到山顶健康通过；r152驱动落脚阈值过远，走出原出口后限时结束。r153直接字段证明真实summit-exit Accepted=1、routeMatch=true、EndingPending=false、completedRunId/lastCompleted均null；EndingHandler=null。WindwardEnding.CompleteRunAsync仅接受LevelId=="summit"，而配置局部入口为windward-closure-route-summitexitlocal，命中拒绝条件。此入口结局兼容问题先记录，不修改代码/配置。r154出界自然死亡，完整恢复到Top(348,92.64)，健康100。
r155已保存回读并导出earned-after-remaining-coverage-20-r155.bin：同Run123死亡、11贴纸；SHA256 cc3afec13cc79598efe0061a288ea8106f4dd017470ca374007d4645ddec06e8，实文件匹配。原Play20暂停、非转场/死亡/恢复中。测试驱动临时内存模板新增Context判空、进入/续玩前转场检查，不改项目C#。
连接盘点local-interface-direction-ledger-20261109-r155.json对照当前三个测试Graph：33边/66方向，65局部通过、Jump底口反向1方向已试失败。已逐个检查证据文件存在；失败原件/组合后续成功分别引用。不是全关内部/正式端到端验收。
仍需区分山顶9房原Legacy连续输入证据（候选不能替代）。Top已新增原Legacy物理实走，来源房实际输入覆盖由23更新24/33；前9房继续原SummitChapter实走，保持Profile、资源和正式路线不改。


# 首轮覆盖盘点 · 2026-11-09 r229

当前仍为原 Play20、同 Run e0eb80d3608d45d69eb8e62eebe3c535，暂停于原装 SummitChapter 的 Top (385.117,93.640)，健康100、接地、速度0，无转场/死亡恢复中状态。没有重复启动或恢复旧归档。

## 覆盖与结果

- 33/33 来源房已有真实输入证据；这是测试覆盖数，不是通过数。原序章仍为 Legacy W 诊断，原山顶仍为 LegacyDiagnostic，不能代替正式 Profile 资格。
- 已声明三张测试图共33条连接、66个方向都有局部测试记录：65通过、1失败（JumpMushroom底口回落）。版本范围以 local-interface-direction-ledger-20261109-r155.json 为准；候选的反向证据不冒充原装正式路线验收。
- 原装山顶10房主线及9条前向连接本轮在同一 SummitChapter 中实走完成（r156–228）。Wall/FromWall/Jump失败后完整自然恢复，调整真实按键起跳/转换时机后通过，没有改物理或布局。原装结果见 original-summit-main-results-20261109-r229.json。
- MoveWithCloud 与 TwoCloud 第二朵云的启动、自然到期、碰撞关闭、失去支撑、自然死亡恢复和重新登乘已补验。TwoCloud追云失败输入原样保留。
- TravelWithMantis右入口经原生螳螂/蘑菇到左高台通过；左高台返回尝试失败，单列P04。Crossroad Left5↔Travel Right2局部双向通过。
- 原装 PrologueExitLocal→ForestChapter、ForestExitLocal→SummitChapter 真实出口转场完成，稳定抵达后保存/返回/继续通过；不是从序章A开始的连续全流程证明。森林转场期间驱动过早采样/续玩异常未抹除，之后稳定实际抵达与续玩成功。
- 11贴纸保存记录保留。本轮累计死亡118→126，均完成自然恢复；不得把刻意云到期测试或输入失败统一认定为产品缺陷。

## 暂存失败与限制

P01 FlyingMantis默认/右岸到Top3、P02序章C长缺口、P03 JumpMushroom底口反向、P04 Travel左高台返回本次走法失败，均保留待集中处理。FollowCloud云下直接再登乘仍是辅助路径历史失败/待复核。

新增P05已在原 SummitExitLocal（r153）和原 SummitChapter（r227）复现：真实终点 Accepted=1、路由匹配，但 EndingPending=false，完成记录为空。WindwardEnding.cs 的 CompleteRunAsync 只接受 LevelId="summit"，配置章入口却为 windward-closure-route-summitchapter / summitexitlocal，导致结局拒绝。按用户排序只记录，未修代码。

因此，首轮来源房输入与声明图局部方向已有完整覆盖清单，但全关通过、正式能力资格、全新游戏到结局验收尚未完成。不得将65/66局部接口通过解释为全部关内路线通过。

## 保存、保护及异常

r229最新存档2181字节，SHA256：8f57d66ab47179c198d7df3306db03ab7dba1dea08a3d76100a09c576a7e7884，已重新读文件核对。126死亡/11收集，同Run，未产生结局完成记录。归档仅备证，不恢复。

67个受保护来源文件（33场景、33Room及冻结设计JSON）指纹均与基线一致，见 protected-layout-after-r229.json。本轮未改产品C#、设计JSON、已确认布局或正式图；仅增加隔离Left5测试入口与测试文档/输入驱动。没有新增网页发布。

Console保留2条测试驱动时序异常：Exception: return failed；InvalidOperationException: 当前没有可编辑的 Windward 产品会话。不能报告Console零错误，亦不能据此认定产品转场失败。当前Play暂停且不在编译/导入中。

后续先依此清单统一处理失败项，再复测原失败路线及相关正反向、恢复和保存；本轮未提前开始修复。


## 2026-11-09 集中处理：结局门禁修复与其他原因核对
P05已在原装SummitChapter实走复测通过：正常最新保存离场后为编译受控切换Play，未导入历史档；MCP显式编译/域重载、新MVID和Console确认后，继续当前槽位沿原台阶到出口，完成记录保存、重复拒绝、离场及完成槽位恢复均通过。126死亡/11收集不变。最终暂停结局页，无玩家，EndingCommitted/PageReady=true。两条证据导出Vector2自引用异常保留，导出已改为标量后成功。产品仅改WindwardEnding.cs，67保护指纹不变。P01–P04只核对原因并提供方案，未改布局/JSON/Graph。完整报告：[ending-levelid-fix-and-deferred-plans-20261109.md](ending-levelid-fix-and-deferred-plans-20261109.md)。

## 2026-11-09 四处失败记录复核
按用户要求改为先审阅记录并提出可能方案；未开始新一轮、未操作结局现场。Jump明确为原阶梯覆盖回落缝；Flying/C/Travel区分已观测失败机制与尚待证明的不可达。详见 [四项原因与方案](four-failure-record-review-20261109.md)。本次无代码、布局、JSON修改，无新增实走通过。


## 2026-11-09 用户选择与老项目对照
2按用户判断预期可通，保留W/布局待走法复测；3已删底口右侧世界X18/19两块原生单向踏板的视觉与碰撞，保存重开确认，左侧台阶保持。官方Start完整预检拒绝，未进入Play，未绕过；两方向新布局待复测。1/4老项目来源哈希30/2922项匹配，关键横板/上壁原版已有，Travel扩大上层区域主体完全相同；Flying顶部/右口适配差异另列，均不据此判设计缺陷或通关。67保护文件仅Jump源场景授权变化，66项保持。详见[old-project-review-and-jump-removal-20261109.md](old-project-review-and-jump-removal-20261109.md)。

## 2026-11-09 老项目33房参考归档与Travel接续
已将32个原房三种静态参考图及新增过渡房的ContextOnly区域参考共97张导入项目，33房完整建索引并逐图校验来源哈希。Travel授权改动已保存；r237登乘成功、r238死亡，已自然恢复到右检查点并暂停，三房运行复测未完成。详见 [归档与接续记录](original-reference-archive-20261109.md)。

## 2026-11-09 同一暂停会话三房实走复测
沿用 Play23，无重启/旧档恢复。Travel 移位蘑菇原生弹射通过，但到左高台仍失败，新回程后半段未覆盖；独立左高台诊断预设完整预检拒绝，未启动。C 原W长缺口新尝试未通过，测试策略错误与真实失败分开。Flying 默认经原生载具到右岸通过且原检查点生效，上层Top3未通过。本轮无源布局/JSON修改，Jump由用户测试。本隔离档12死亡/0收集，最终自然恢复后正式保存成功，仍暂停Travel右检查点、健康100。详见 [三房复测结果](three-room-retest-results-20261109.md)。

补充：继续完成 C 出发岸向外墙跳分支诊断。r280定位未触墙，r282依据只读射线确认的X71立面实发外跳，仍在到达对岸前过低死亡；均自然恢复。最终状态修正为同一Play23暂停C原检查点(64.5,-4.11000872)，健康100，正式保存成功，独立档累计14死亡/0收集。以三房报告及current-state.json最新状态为准。

## 2026-11-09 序章C人工试玩交接
用户请求重新打开。实查原Play已退出、无活动Trial/清理/编译，因此只启动一次既有PrologueC独立人工预设，正式预检后就绪；不使用自动Probe，实体键盘输入开放，Game视图聚焦，Play未暂停。原W、F锁定，布局未改；隔离存储见prologue-c-manual-handoff-20261109.json。用户开始人工验收，未继续自动输入。

## 2026-11-09 用户纠正C需F及低帧率定位
此前选Locked入口是错误测试条件，无F失败不作为正常可通关性判断。已在同一人工Play正式保存/离场/进入已有Single_Ready，实际wave=true/uses1，J挥旗。CPU时间线：Ember试玩Tick每帧约25–33ms，项目中心慢帧重绘约22–27ms。已关项目中心与Profiler，帧率仍不稳定，未宣称根治；未改框架包或布局。详见[诊断](prologue-c-ability-and-editor-fps-20261109.md)。

## 2026-11-09 用户确认C通过，本轮收束
用户确认正确F能力下C能通过。MCP观察对岸柱顶(83.01486,-6.11001253)健康100、接地，正式保存成功并离场退出Play，现无活动Trial。P02关闭；错误Locked条件的失败只保留历史诊断。其余Flying上层、Travel新回程、Jump用户测试和编辑器性能问题保留，不继续执行。详见[收束记录](closeout-20261109-user-prologue-c-pass.md)。

## 2026-11-09 FlyingMantis人工试玩交接
用户要求打开剩余三房之一，已选择Flying。实查编辑态后只启动一次已有严格单房Profile FW预设，实际wall-jump/wall-slide/flag-wave允许，事件为空，wave=true/uses1、健康100。Game聚焦、未暂停，实体键盘接管，无自动Probe输入，布局未改。证据flying-manual-handoff-20261109.json。等待用户人工结果，不预记通过。

## 2026-11-09 Flying用户判定不可通过，切换Travel
用户原话：换一关，这关记录为不可通过。已将FlyingMantis记为用户人工判定不可通过，保留前段/接口历史通过，不编造具体卡点。实查用户已退出Play，准备只启动一次Travel新布局FW人工试玩；无布局修改。

## 2026-11-09 Travel不可见支撑与镜头反馈
用户截图角色悬空。只读预览A/B复现螳螂Default层被WW背景/地形装饰遮挡，临时换机关层即显现，碰撞不变；未保存源场景。当前1×2连接框42×48同时作为镜头约束，与老相机41×22单屏取景不同。辅助踏面inactive已排除。现用户已退出Play，未重新启动，问题仍待修复复测。详见[诊断](travel-invisible-carrier-camera-review-20261109.md)。


## 2026-11-09 Travel 单屏与载具修复
真正房间定义改为1×1（42×24）；统一镜头视口限界修复，载具显示层纠正。真实FW登载和正式加载集成通过，288项数学检查及24项运行时镜头检查通过。完整路线仍待人工确认。详情：travel-single-screen-camera-carrier-fix-20261109.md（passability-20261107 证据目录）。不改变既有全覆盖通关结论。


2026-11-09 双端标准接口仅预览：travel-crossroad-standard-preview-20261109/方案说明.md。建议Travel整房下移11格、Right/0和Right/2分别配Crossroad Left/6和Left/8；局部接口+1/−3，Crossroad复用旧下口为上连接并新开底部下口。未实施，未增加运行通过数，当前试玩未操作。

2026-11-09 用户否决Travel下移11格方案，未实施。原图确认A为暗室↔岔路中段、B为检查点↔岔路下侧平台，不能复用不同层级出口。原图对照：travel-original-connection-review-20261109/comparison.png。暂未形成新的施工方案。

2026-11-09 按老图上下两路给出外侧缓冲区预览：travel-original-route-buffer-preview-20261109/方案说明.md 与 before-after.png。原Crossroad上下接入点均保留；候选扩为2×3，Travel及左侧两房刚性移动，新接口双端标准。扩房/新增路线/镜头变化为明确代价；未获采用、未写Unity、未改设计JSON，运行状态与通过数不变。

2026-11-09 直接Mountain来源复核完成：mountain-source-recheck-20261109/核对与方案.md。原Scene两实例/行号/Prefab/变换和2923可读来源文件SHA核验；97张参考重新生成后与旧版逐张一致，已刷新项目33项索引（32原房＋1上下文）。原坐标图与只使用Mountain像素的标准接口候选已出；扩房/刚性平移为未采用预览，无Unity关卡/设计JSON写入，无运行通过数变化。

2026-11-10 用户否决所有2×3外扩与长阶梯候选，均未实施。只读局部门口可行性核算：travel-local-feasibility-20261110/calculation.json；当前房框固定时，上下独立双标准口无局部解；上+1/下−3仅Travel合规，Crossroad偏槽1/3。相邻槽连成连续宽口不保留两条独立口。local-preview.png为失败试排示意，不作施工授权。无Unity写入、无测试状态变更。

2026-11-10 用户澄清保持Mountain原三房连接。直接源核对第三房FallingMantis：原Forest场景实例608916339，行260712。三房候选见three-original-rooms-20261110/plan.json和three-room-preview.png：Falling整体右移42直连Crossroad，Travel整体下移1、两口局部回接；Crossroad原1×3不变，Approach仅从候选路线退出并保留资产。三条连接中2条标准/1条保留口，不能宣称全标准；32活动房框无正面积重叠，未验证框外物件/真实FW，无Unity写入。

2026-11-10 用户指出Falling应单屏、右房按1×2试排。本轮直接核对Mountain原Collsion世界顶点：Falling高23，Crossroad高60。两左1×1对右1×2可令三接口标准配对Y179/155/141（B较当前下移4），但右房48外框无法装入原60实体跨度，此候选顶部2/底部10实体跨度落框外，不能作为门口微调落地。预览three-room-size-check-20261110/size-check.png；未写Unity。前一候选Falling1×2沿用当前房型不再视为最终判断，须按原单屏重新制作检查。

2026-11-10 Crossroad原图全邻接讨论包完成：crossroad-neighborhood-20261110/index.html / overview.png / connections.png。直接核对Mountain Forest原Scene指纹，7原房/6直接邻房/8通道，带DandelionBounce与EndOfForest外延背景。原实体范围和相机触发范围分开标注；当前9条相关图边、保留口与新增Approach链逐项列出。无改造方案采用、无Unity或设计JSON写入、无Play操作。

2026-11-10 按完整Crossroad老图出全组保守候选：crossroad-group-plan-20261110/index.html及before/after.png。Crossroad不扩1×3；Falling右移42并按1×1候选、恢复直连；Travel下移1、两口局部回接；Approach仅候选退出保留资产。A/C拟标准、D/F/G/H既有固定槽、B/E兼容非标准。全部实体/真实FW待复核；32活动房框无正面积重叠，67个源资产指纹前后不变，无Unity/JSON/Play操作。

2026-11-10 用户追加B下移规范化。已修订候选B目标为Y137.5–144.5、中心141（世界下移4；Travel整房下移1后局部下移3）。Travel Right/2标准匹配，Crossroad当前框无同位置固定槽，双端标准化仍待解决。见crossroad-group-plan-20261110/B下移修订.md。未写Unity。

2026-11-10 B双端固定槽整组核对：crossroad-b-group-constraint-20261110/约束核对.md和完整before/after.png。穷举配对仅Cross原点87.5/111.5/135.5可同配A155、B141，都会移动底口（Rest锁定125.5），故现有规则下无满足其他连接不动的局部方案。after明确失败状态，不作为已合规候选。67源资产未变；需用户权衡规则扩展或布局联动，未默许任何放宽、无Unity写入。

2026-11-10 用户允许整房联动。整组联动候选crossroad-linked-solution-20261110/：18原房，13房蓝组↓14、Wind/End↓7、Travel↓1、Falling→42且单屏、Cross核心↓7/框↓14；原21边撤过渡链恢复直连为20边，全部端点范围和接缝平面一致，活动框无重叠。B Right/2↔Left/5双端固定槽；E保留兼容口。Cross局部最大7格/6格深短接、D7格喉道为明确代价，未验证实体可施工或真实FW。完整before/after、局部尺寸、20边表及说明已保存，67源文件不变，无Unity/JSON/Play操作。此前固定其他接口世界坐标的无解结论不适用于用户新许可范围。

2026-11-10 用户明确专用积木新规则：Falling与Between均1×1，周边普通标准槽，Crossroad标准侧口大小但可特殊位置。新方案crossroad-special-block-20261110/：Cross不移动，只有B专用位置；Between内容↑4、单屏框125.5..149.5，E中心131不变扩4→7并成为普通标准配对；Travel↓1、Falling→42。20边几何配对且口位均在本边内、18活动框无重叠。既有引擎不支持专用/标准混接，需显式规则实现，未冒充引擎验证通过。原r3补实与框外伤害保留，不据裁图删除。67源文件无变，无Unity/JSON/Play操作；大范围联动方案已标取代未采用。

2026-11-10 最新追加B不动：Travel与Crossroad同时为此处专用配对，B两端Y141.5–148.5/中心145/净高7不变，取消下移4和局部下调3。最新完整before/after及B近景见crossroad-travel-special-fixed-b-20261110/。其他单屏恢复/Between↑4和E净高7方案保持；Travel整体↓1后门口局部上接1以保持世界口位。20边几何配对，67源资产无变，专用规则仍待实现，未写Unity。

## 2026-11-10 专用配对方案实施中（以此取代仅预览状态）
用户采用 B 原位方案，并追加 E 也作为 Between/Crossroad 专用位置配对；Between 仍恢复 1×1、内容↑4，E 不再迁就固定槽。底部坠落伤害区限定至 Between 房内最低一格 Y125.5–126.5，原横向范围保留。
本轮启动前通过 Unity MCP 核实 Edit、无活动 Trial，未重复启动或恢复存档。已实现显式同组/互指配对规则及普通编辑器保护，经主动编译、域重载、新 MVID 和 Console 0 编译错误核验。四内容场景和五个 RoomDefinition、四条相关图均已写入；Falling→Crossroad 恢复直接连接，Approach 资产保留退出图。
B 保持 X212.5/Y141.5–148.5；A 保持 X212.5/Y151.5–158.5；E 新专用口 X254.5/Y131.5–138.5（Between 归位后的原入口中心135，仅扩净高至7）。三组均只登记指定对侧，不能冒充通用槽。Travel ↓1、Falling →42、Between ↑4，各自从冻结备份施工一次；失败草稿回退后重做留有记录，绝非在已移动版本再叠加位移。
场景实际碰撞使用 __BatchSolidGeometry_20261107，不只 Tilemap；最终保留原合并表示，仅裁受影响门口和 Between 错误扩展边界，不激活旧停用地形/踏板，不重复生成整套碰撞。A/B/E 补有归属与可见图的局部门口薄踏面。Travel 原默认/检查点仍随整房↓1；B 到达点避开检查点，Crossroad Right/3 原到达点修正至现有地面上，底口优化单向平台纳入原支撑登记。均不改关内地形布局。
当前已通过严格 Profile FW 预检并实际完成 B 双向切房（crossings=2、事件空、生命100、真实墙跳/滑墙/挥旗）；Travel 单屏镜头稳定后 X191.5/Y147.6875、半高11.8125。A/C/E 及其余受影响通行、镜头、保存重开保护比较仍在执行，不能记作整批通过。证据与接续入口：special-pair-implementation-20261110/。

## 2026-11-10 专用配对实施结果
已采用本轮追加的 E 专用口方案，四房写入及重开核对完成：Falling/Between 1×1，Crossroad 仍1×3，Travel↓1/Falling→42/Between↑4只应用一次。A/B 世界位置保留，E 按 Between 归位后原中心135配对，净高7；底部伤害限定 Between 内最低一格 Y125.5–126.5。
真实FW实走 A/B/C/E 共8个方向通过。C补从原检查点区域跳回门口再出关；Travel关闭预览后，从真实默认检查点跳出B并返回，生命100，地形/载具/固定镜头正常。Between最低行伤害实测死亡后完整自动恢复，recoveries=1、生命100。跨口未种入事件、未加能力或瞬移。完整挑战路线与人工体验不据此关闭。
最终12个启用Portal逐轴/落点/净空保存重开核对失败0；连线图三个有效图同步排版，主森林18房/20边、接缝世界及图示对齐；旧能力迁移图保留基线错误。四房缩略图已从保存后场景重新捕获。67冻结文件中58项不变，9项仅为授权四定义/四场景/森林主图；保留Tilemap格子素材/矩阵/颜色/标志未变。清理 Travel 框外旧右边尾段48格及2个合并矩形，避免侵入恢复后的Falling范围，不改房内布局。
扩大 Crossroad 全部一跳邻居预检仍发现 Rest、PlatformlessJump、WindAboveMantis 的旧落点/接口/原支撑登记问题（对应文件指纹未变），CrossD扩大邻接组预设因此没有启动成功，未绕过预检。未宣称全组/33房全部通过，也未进行本轮线上新版发布。
详见 [实施与验证](special-pair-implementation-20261110/implementation.md)、[保存后总图](special-pair-implementation-20261110/index.html)、[遗留预检清单](special-pair-implementation-20261110/expanded-cross-neighbor-preflight-blockers.json)。四房新增12份plan/whitebox/runtime回执。当前Play已结束，无活动Trial，原隔离/正式存档未作为兜底恢复。


## 2026-11-10 Rest / PlatformlessJump / WindAboveMantis 预检收束

- 原因均为配置/登记：Rest 顶口落点与原薄平台登记；PlatformlessJump 默认/原检查点恢复与 Left/2 到达点；Wind Left/2 到达点；两房停用旧生成端口共 3 个。已保存，设计 JSON 和原布局未改。
- 六条连接十二个方向本轮真实 FW 通过：Rest↔Crossroad、Rest↔DandelionBounce、Platform 上/下口分别↔Crossroad、Wind 左↔Crossroad及东↔EndOfForest。
- Rest 顶口→原检查点→底口通过；Platform 默认点→上口通过、实际死亡恢复到新原检查点坐标通过；Wind 默认点→地面发风→实际骑载具→原蘑菇弹射→花→右岸→End 通过，花风场门禁禁用/恢复通过。全部隔离严格 Profile FW，events=[]，未种入事件或跳过资格；不替代序章起点全程验收。
- 邻房加载发现上批整房位移遗漏的四张贴纸目录坐标，已只同步 AdoptedStickerCatalog（Falling 1 / Travel 2 / Between 1）；保持身份/实物/固定位置校验。重载 Crossroad 全部邻房，Console 0；未宣称四张实际收集保存通过。
- 主动 MCP 编译/新 MVID、11 严格入口 Capture/Analyze、三房保存重开、原支撑正反测试及 Tilemap/几何/Graph 保护核对通过。结束 Edit/无活动 Trial。
- 详细证据：[本轮实施记录](neighbor-preflight-20261110/implementation.md)、[更新蓝图](neighbor-preflight-20261110/index.html)。历史失败保留；本轮无布局改动待审批，不改变其他未完事项，不宣称 33 房全流程/所有支线完成。

## 2026-11-10 最新剩余验证盘点

已按后续成功覆盖旧状态，区分实测失败、当前版本未测、用户自测及可选辅助路线。权威剩余清单见 [剩余验证盘点](remaining-verification-20261110.md)。Flying 上层仍失败；Travel 新布局前段失败/回程未覆盖；Jump 删板后两方向留用户自测；整房归位后的四张贴纸实收保存、BrokenRoad 隐藏墙证据和正式连续端到端验收待补。C、结局门禁、最新三房预检不再列为未关闭。旧65/66为旧图统计，不沿用到当前改图版本。本次仅整理文档，未启动Unity或变更资产。


## 2026-11-10 用户决定：Flying / Travel 不可通过，暂缓收束

FlyingMantis 与 TravelWithMantis 当前版本统一标记为“不可通过，暂缓处理”，退出当前主动测试/修补队列。Flying 未过范围为右岸到 Top/3；Travel 去左高台未过、新回程尚未完整实走。已通过的局部接口、镜头/载具显示及恢复证据保留，不把未测回程伪记为实测失败。Travel 贴纸1/11随房暂缓。详见 [两房收束记录](two-room-deferred-closeout-20261110.md)。剩余清单和 room-results 索引已同步。本次仅文档整理，无Unity操作、资产/设计JSON/布局修改或发布。其他问题按独立待办处理，Jump仍留用户自测。


## 2026-11-10 地图版本与文件整理接续

完成文件/GUID/Graph/Level/Trial/工作台入口只读盘点，新增[地图版本关系与整理索引](../../map-inventory-20261110/README.md)和逐文件清理提案。主菜单仍运行原整章Legacy，ConnectionClosure为当前逐房采用源，山顶FW候选继续隔离；当前森林18房20边。Flying/Travel暂缓与Jump用户自测决定保持，未增加验收通过结论。仅整理文档/索引并修复明确规范链接，未启动Play、恢复存档、改JSON/Unity资产/布局/绑定或清理历史证据。移动/删除/批量归档候选见索引，待用户按具体编号确认。


## 2026-11-10 最新采用关卡美术引用与清理清单

按用户授权只核查并列清单，见[美术引用与具体删除提案](../../art-cleanup-20261110/README.md)。以当前32房为主，同时保护未切换的正式Legacy路线、编辑器素材目录、当前测试和Approach保留决定。17464份导入资产依赖与场景字符串加载已核查；R1/R2/R3为独立候选，R4先查服务占用；中间地图仍有旧工具或证据引用的项目单列。无删除、移动、重命名、资产/JSON/布局/路线修改，无Play/编译/构建/发布，不增加验收通过结论。Flying/Travel暂缓、Jump用户自测和所有原成功/失败证据继续保留。
