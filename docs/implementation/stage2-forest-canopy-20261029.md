# 相邻森林小关制作候选（2026-10-29）

> **本组限定验收完成（2026-10-29）**：27项选定Editor回执通过，1900采样、镜头归属偏差0、最多1玩家、BGM每会话一次、run稳定；新Windows构建48.36秒/218.89MB/0构建错误警告，独立Player相邻加载、原危险区死亡恢复、保存继续、Menu清理及退出0通过。原返回失败后落实两格回落接缝；载具一次死亡重复通知已修复并严格复验。原动态平台直接起点的失败及完整内部主路线等边界仍明确保留。下文“待授权/运行中”为发生时点，最终结果见文末与[27项汇总](evidence/stage2-forest-canopy-20261029/editor-summary.json)，不是两新关全路线或阶段2整体签收。

> **新授权接续（2026-10-29）**：用户明确回复“授权这组两新森林小关定向验收，采用固定对接区段候选规则并实测，继续推进。”[授权回执](evidence/stage2-forest-canopy-20261029/authorization.json)已保存；固定对接区段候选现已获准实施并实测，下方“待授权/尚无答复”保留上一轮制作时点。范围仍限两新关及相邻接缝，尚未运行的项目不能记通过；本轮新基线保护14388份已有文件，观察器和运行回执使用新路径，不覆盖旧证据。

本轮运行增量：新观察器主动MCP编译，Editor MVID1688e99f-5554-4cd4-a567-ef180a8b8954、无编译失败，Console0后才启动。四新入口12种挥旗状态＋MF旧左口3态[15项全部通过](evidence/stage2-forest-canopy-20261029/editor-5072444e3c934df08ea082c3c87c4453/complete.json)。[Stand↔Bounce](evidence/stage2-forest-canopy-20261029/editor-7cb50c46d73449a98a9e98a3c24aa800/S-O.json)已实际往返、邻居增卸载、同一player/run/BGM一次/无死亡；两个新检查点正式启动、保存返回继续通过。MF→Stand上行成功，但[原返回输入失败](evidence/stage2-forest-canopy-20261029/editor-7cb50c46d73449a98a9e98a3c24aa800/M-S.json)，最终停在(74.15898,46.63999)上层地面，return-left超时；不记双向通过。下一步只在新候选必要接缝制作回落口、同步出生并复验，不启用DropThrough。其他原机关/恢复/构建尚未完成，按后续真实回执续记。

> 本轮已实施两份独立内容 Stand on Mantis、Bounce the other way，并在新的 ForestCanopy20261029 候选中接续旧四节点。10种直接受影响的入口/内容组合正式 Edit 预检、60套试玩配置冻结、源内容对照与旧锚点兼容检查无错误；主动 MCP 编译并确认新程序集已加载。**本轮尚未进入 Play、未构建、未执行 Player 验收**，不能据此签收新关或双向通行。新长测试已提出具体范围及预计25—40分钟，等待用户明确授权。旧四节点和三条主路线的通过结论保持原范围。

## 工作区与保护

实际工作区 C:/Users/wuyu/My/Windward；MCP只操作 Windward@14c64878d656e2e5，Unity6000.5.4f1。起始 B02Candidate 干净、非 Play/Trial。新基线 `.utmp/stage2-forest-canopy-20261029/before.json` 对14028份已有文件取SHA256，3104条已有Git脏状态另存；既有修改没有被归入本轮或回退。

新内容、图、宿主、试玩配置与截图位于 `Assets/Game/Development/Windward/LevelAuthoring/ForestCanopy20261029/`。原 ForestEntrance20261028、ForestBranch20261029、RoomProduct20261028、RoomCoverage20261028 和旧证据不覆盖；旧四份内容复制到新候选后只在新 MF 副本上接上接口。原正式三关、GUID、认可 Scheme、包/模板、字体及真实存储保持。

## 独立内容与原机制

| 小关 | 稳定身份 | 原根/Tilemap | 保留内容 |
|---|---|---|---|
| Stand on Mantis | wwr-forest-7553d1e6c32e272b | 24 / 10 | 原地图、秘密墙、1原检查点、1完整危险区、原螳螂载具和2格塌陷平台及其支撑 |
| Bounce the other way | wwr-forest-2df1548254742f3d | 22 / 10 | 原地图、秘密墙、1原检查点、6完整危险区、2方向蘑菇、3格塌陷平台及其支撑 |

[源清单与检查点旧新映射](evidence/stage2-forest-canopy-20261029/content-created.json)、[46根/20地图指纹及Prefab/碰撞/启用状态对照](evidence/stage2-forest-canopy-20261029/new-content-proof.json)均已落盘，errors为空。没有移动Tile、Grid、Anchor或原机关；新内容中玩家与宿主参与者均为0。最初source-roots里的cells取自GetUsedTilesCount，表示不同Tile资源数，不能当非空单元格数；实际HasTile计数另见[source-map-counts](evidence/stage2-forest-canopy-20261029/source-map-counts.json)。

原螳螂为既有 WindwardCarrierMotion.Mantis，复用正式EntityTranslationSupport2D、弹射和表现脚本，不新增NPC/机制/Manager。新宿主静态life.carriers仍为空，由现有Chapter的内容载具租约登记这1个载具；跨场景死亡绑定的实际运行仍待验证，不宣称仅有静态数组即已通过。[载具/支撑/表现和两平台配置对照](evidence/stage2-forest-canopy-20261029/carrier-platform-configuration-proof.json)6组件参数/引用一致。两原方向蘑菇参数在内容指纹中逐项对照，不假设都是向上。

两检查点保留原触发器和身份，仅落地规范化 RecoveryPosition：Stand (59.96,61.93)→(59.96,61.66)，Bounce (94.75,59.75)→(94.75,58.66)。[检查点与引用预检](evidence/stage2-forest-canopy-20261029/content-checkpoints-and-references.json)确认有静态支撑、无阻挡重叠、适配诊断无错误。相关死亡恢复/保存继续未运行。7条危险区在两新关中完整保留且归属有明确源记录，累计尚待审查的危险区归属由64减至57，不代表已逐条致死验收。

## 接口规范化候选

此前用户接受十二槽取三等分中点、实际通道边界及关内合法出生偏移。新接缝发现：按Stand整块矩形底边均分的原候选x84.333落入实墙，而原单向平台通道在x76—83。因此另提出“每边可配置固定对接区段，区段三等分、仍共12槽”的可逆候选，已说明暂按该假设制作。**这项D15细化尚无用户明确答复，不写成已确认产品决定**。默认无区段的小关继续精确使用原整边公式。

项目新增 WindwardRoomEdgeSpan/room.Anchor(port)，图连接校验、实际出口预检和编排端口统一读取此锚点；实际内容出口同步到声明坐标。有效区段须在对应边内且有限正长度、每边最多一个。没有删除物理预检，也没有把运行对象移到玩家Scene绕过登记。

| 接缝/对象 | 原位置/候选问题 | 新候选锚点与出生 | 调整范围 |
|---|---|---|---|
| MF旧左口 | Left/1 (60,24.416667) | 完全保持 | 新副本连接框上边41.416668→43.75；Left固定区段保留旧整边值 |
| MF Top/1 | 原没有正式小关上口 | 锚(80,43.75)，出生(80,40.66) | 新10×1出口；相机检测上边40→43.75，原跟随镜头/限位形状不变 |
| Stand Bottom/1 | 整矩形均分x84.333入墙；原通道x76—83 | 固定段[76.5,83.5]，锚(80,43.75)，出生(80,45.66) | 新10×1出口；相机检测下边45→43.75，左右51/91；静态镜头姿态不变 |
| Stand Right/1 | 原右台阶通道 | 固定段y[57.75,63.75]，锚(91,60.75)，出生(89.5,58.66) | 新1×6出口覆盖实际台阶通道；地形不动 |
| Bounce Left/1 | 原镜头检测左边91.75 | 同y段，锚(91,60.75)，出生(96.5,58.66) | 检测左边→91，新1×6出口；出生向内避开Ready反冲；地形不动 |

完整参数及相机检测旧新范围见[interface-wiring](evidence/stage2-forest-canopy-20261029/interface-wiring.json)。图中新增MF.Top/1↔Stand.Bottom/1、Stand.Right/1↔Bounce.Left/1双向候选，旧三条连接保持。双向是**待验目标**，不是实际通行结论。

已核对[认可Scheme的能力装配](evidence/stage2-forest-canopy-20261029/approved-abilities.json)：WallSlide/WallJump启用，DropThrough、AirJump、Ledge等未启用。上下接缝原单向平台的返回路线尚未实测，不能假设按下穿过；后续只用已有输入/能力验证，失败则保留失败并局部修订候选，不能自动增加能力或静默改成单向。MF原完整主线通过也不等于新上口路线通过。

## 编排和试玩接线

新图6节点5连接、同一正式Gameplay宿主；当前小关＋直接邻居加载策略及检查点/跨界依赖沿用已实施服务。10个启用入口 × 单关/邻接 × Locked/Ready/Spent = 60套新的Trial/PlayerConfig/Level，正式入口标识仍使用既有forest/entry，避免入口恢复归属变更。必要能力与测试已解锁挥旗仍分开，所需能力未指定、Grade未评级。

三张新预览使用独立内容＋共享宿主背景，包含新两关及扩展边界后的MF新副本；旧截图不覆盖。PNG/导入尺寸分别720×414、720×414、720×654，NPOT None，保持宽高比。实际[编排窗口截图](evidence/stage2-forest-canopy-20261029/graph-stand-100.png)已查看：固定100%、仅平移，1×1方块与MF的1×2版型显示保持；端口按固定区段的实际位置映射，而非强行居中对齐。截图时只临时补偿EditorWindow捕获DPI并已恢复，不改变产品缩放。

## 已执行验证及失败/待验

- [预检](evidence/stage2-forest-canopy-20261029/preflight-initial.json)：直接受影响的MF左/上口、Stand下/右口、Bounce左口，各Single/Adjacent Ready共10组合，0错误；只有原章节出口未采用的Info。60套配置Capture无错误，不宣称60套都做了完整物理预检。
- [旧锚点兼容](evidence/stage2-forest-canopy-20261029/legacy-anchor-compatibility.json)：12旧描述/144锚点、4旧图/84旧Trial冻结无错误；默认锚点与旧公式逐值相等。没有重跑旧Play。
- [冻结与物理负例](evidence/stage2-forest-canopy-20261029/span-freeze-and-physical-negative.json)：仅内存克隆修改新区段/到达状态，旧冻结副本不受影响；故意使声明连接仍对齐而真实出口未同步，正式适配器仍拒绝“实际出口触发区与端口数据不一致”。临时对象已释放，不写源资产。
- 每批C#主动MCP refresh all/compile=request。最新[加载证据](evidence/stage2-forest-canopy-20261029/compiled-wiring.json)：Editor MVID653f2db3-763d-4dce-be5d-aae5441d501b、运行程序集2290f004-30c9-405b-a475-9382804625a1；非编译/更新、scriptCompilationFailed=false，随后Console0。没有在编译未完成时启动Play。
- CreateWiring第一次MCP返回空/false时原执行仍在继续；未重复提交。按规范等待30秒，第1次同实例查询恢复，核对60份资源和完整回执后继续，不把传输失败写成资源制作失败或实测通过。
- 尚未执行：四新入口12态、MF旧口短回归、两处往返/邻居增卸载、两新检查点保存继续/完整死亡恢复、原载具承载/风驱/死亡返源、两平台周期/两方向蘑菇真实触发、停止/取消、新Windows构建和Player。前面已请求本组明确授权，未借用上一轮授权扩大测试。

## E/W状态与接续

E05-R1/R3仍部分完成，本轮推进两新独立小关和真实接口候选；E05-R2原已通过限定样板保持，新两关运行验收未通过也未失败，属于未执行。E05-R4未评级、未制作X；W19—W21及阶段2不整体签收，阶段3不启动。其他森林/山顶、可选分支、全部危险区逐条恢复和新两关完整主路线均未覆盖。

[本轮保护复核](evidence/stage2-forest-canopy-20261029/protection-final.json)对原14028份文件检查；预期旧文件变化仅5个项目C#及两个入口文档，其余新文件位于新目录。字体34份和真实存储保持，旧候选/旧证据无差异。保护基线及源码备份保留；未提交、推送、发布、修改包/模板或切换正式路线。

交接前[编辑现场检查](evidence/stage2-forest-canopy-20261029/handoff-edit-state.json)确认新MVID、非编译/更新/Play/Trial、B02Candidate干净和画布scale(1,1)。该时点新图/三描述还有待保存标志，随后仅针对新目录保存这些资源；[保存后状态](evidence/stage2-forest-canopy-20261029/saved-new-candidate-state.json) graphDirty/roomDirty均false，5份项目字体/材质/图集dirty均false。未执行全局SaveAssets，未保存旧候选；再读Console错误/警告0。较长验收授权仍待回复，当前不是“通过后可人工验收”的交付。

## 本次授权后的最终运行结果

用户已明确授权本组，固定对接区段候选也获准实测。新增Editor观察器仅走EmberLevelTrialSession正式入口、独立存储和限制到虚拟键盘的GameInput，不修改运行位置/速度/生命/能力/机关，不直接调用TryEnter制造命中。所有用例停止后均有干净B02、非Play/Trial/清理回执。最终选择27项实际通过样本；原始10项失败文件和早期较弱载具观察均保留，不只展示成功。

| 范围 | 最终实际结果 |
|---|---|
| 入口 | 四新入口各Locked/Ready/Spent共12态，加MF旧左口3态通过；Stand下口在接缝修订后3态重新通过。关卡所需能力仍未指定，未把要求授予玩家 |
| Stand↔Bounce | 真实输入往返、两次跨关及邻居增卸载；同一player/run、BGM一次、无死亡恢复 |
| MF↔Stand | MF正式上口连续上行并在Stand落稳，随后经新回落口返回MF地面；两次跨关、实际卸载、同一player/run，无死亡恢复 |
| 两检查点 | Stand原检查点和Bounce原检查点，各自正式检查点启动、保存返回继续及继续输入站稳 |
| 原危险区 | Stand 1434667926、Bounce 444947562均在健康降零时记录真实重叠StableId，完整恢复、保存继续及输入站稳；其他6危险区没有逐条致死验收 |
| 原螳螂 | 实际HasRider、原风场Strong/Weak响应、原危险区致死；修复后1 DeathImpulses、1 DeathReturnRequests、1 OriginEventCount、1 ReturnCount，同一玩家恢复站稳，Returning=false |
| 原平台 | Stand 1137387767、Bounce 578296993均观察到Counting→Hidden→WaitingForClearance→Ready。Bounce最终从原右方向蘑菇接既有挥旗、实际落上平台，死亡后在合法静态起点恢复，平台完成净空恢复 |
| 原方向蘑菇 | 334394813实际向右/向上弹射，449786399实际向左/向上弹射；均有原Launched事件和弹射后速度采样。右蘑菇独立样本只验证局部触发/初段弹射，不是其后完整安全路线 |
| 清理 | 每项Stop恢复原干净现场，另有内容准备阶段CancelBeforeReady回执 |

[汇总](evidence/stage2-forest-canopy-20261029/editor-summary.json)逐项指向最终选择和清理：27项、1900采样、cameraMismatch0/maxPlayers1，所有记录中的MusicStarts为1、run保持。CP/死亡的保存返回继续会正式重建玩家，因此仅连续关内/跨关样本要求同一player；没有把保存继续重建描述为原玩家不变。

## 实测驱动的接缝与接线修正

MF→Stand首轮能上行，但原平台封住下行；return-left超时停在(74.15898,46.63999)。只在新Stand候选清除单向Tilemap的(8,-11,0)/(9,-11,0)两格，并停用对应spawn-8/spawn-9源支撑根，保留根身份和原位置；形成世界x[79,81]的可见回落口。Bottom/1锚点(80,43.75)不动，出生(80,45.66)→(77.5,45.66)，其余端口、Tile/Prefab/危险区不动。[旧新映射](evidence/stage2-forest-canopy-20261029/return-seam-normalization.json)及`.utmp/stage2-forest-canopy-acceptance-20261029/return-seam-before-r2/`原字节副本保留。首次制作脚本误把Grid宿主当Tilemap，访问失败后关闭未保存场景，未实施改动；修正为读取实际子Tilemap后才执行。

[规范化后内容对照](evidence/stage2-forest-canopy-20261029/normalized-content-proof.json)46根/20地图errors为空：仅上述两格和两根active状态作为声明例外，其余与源一致；另明确断言源两格存在、候选两格为空。不是把物理变化藏在图位置里。独立背景预览另生成新PNG，旧PNG保留，[实际最终100%窗口](evidence/stage2-forest-canopy-20261029/graph-final-100.png)已查看。

PlayerConfig.Configure不会自动标记已有资产dirty，导致六份配置的77.5出生最初只在内存生效。该问题在构建前字节复核中发现；已明确SetDirty、保存并强制重导入六份新配置，[落盘证明](evidence/stage2-forest-canopy-20261029/persisted-seam-configs.json)均为77.5/45.66且不脏。此前接缝后3态第一帧也为77.5/45.64，与当前落盘值一致，未把仍为旧磁盘位置的资产交付构建。

载具首轮较弱观察完成了返源/恢复，但复核细节发现同一次死亡有两次DeathReturnRequests。WindwardLife.AdvancePresentation原来在RebirthPending期间调用false清除标记，随后同一次死亡尾段再次true通知。现仅在整个死亡结束后清除标记，死亡放置期间保持标记；仍使用现有WindwardCarrierPresentation和内容租约，不复制Manager/载具服务。改前精确源码保存于`.utmp/stage2-forest-canopy-acceptance-20261029/WindwardLife-before.cs`。[最终严格载具样本](evidence/stage2-forest-canopy-20261029/editor-fe73ab183f9f4c5a8ae8ce3c60bba44b/S-Carrier.json)1死亡/1通知/1原点事件/1完成返源通过；中间一次输入未实际承载、停在台阶侧面的超时也保留，未据此宣称修复通过。

所有C#批次均主动MCP请求编译，确认新MVID加载、非编译/更新且无编译失败后读Console，再Play。最终Editor MVIDfca4a8c5-8998-4c0d-9f52-96500292fdda、运行程序集f4ee5dd7-f1e0-486a-8681-3f014bf7c766。一次编译后读到MCP WebSocket未初始化警告，连接仍可用；[更正记录](evidence/stage2-forest-canopy-20261029/compile-console-transport-warning.json)明确纠正同批回执combined count=0字段，实际编译错误0/传输警告1，不删除或改包代码处理。最终构建前再读Console错误/警告0。

## 失败与仍未覆盖的边界

10项失败全部保留于汇总：原上下返回、Bounce危险区输入未到位、载具接近未实际承载、Bounce平台接近失败和两方向蘑菇输入失败。输入修订只改Editor观察器；机关配置、危险区及认可Scheme保持。右蘑菇早期真实触发后又撞原危险区，后来独立样本明确只验证触发及弹射初段，不能写成整段安全通过；平台组合样本则另实测原右蘑菇＋既有挥旗后落到平台。

直接把Bounce塌陷平台当局部起点的首次尝试，平台在正式试玩就绪前已隐藏，玩家健康0/life.dead，未形成可接受的完整恢复回执；这条**动态支撑直接启动失败仍开放**。最终使用已有静态地面接近，完成本组原平台实际触发验证，没有声称动态平台直接起点已通过。浮空/阻挡局部点由正式预检拒绝，扫描后修正为有支撑的静态点，没有删验证或运行中移动玩家。

两新关从正式入口贯穿全部内部主路线、可选分支、所有7危险区逐条死亡和动态支撑直接启动均没有通过本轮完整验收。其他森林/山顶未扩展。E05-R1/R3仍部分，R2既有样板及本组限定结论保持；R4未评级/未制作X，W19—W21和阶段2不整体签收，阶段3不启动。

## 新Windows构建、Player与保护

新构建[报告](evidence/stage2-forest-canopy-20261029/build.json)：`Builds/Windows64/Stage2-ForestCanopy-20261029/Windward.exe`，48.36秒、218.89MB、构建错误/警告0。显式14场景，仅本产物以新的ForestCanopyBuildBoot替换FrameworkScene入口并附加宿主/6内容；原7场景注册不改，不切换正式路线。引导启动Stand右口Adjacent Ready，独立存储和证据为player-18523773293c4f789fc12e21d8fb7c6f。

[Player回执](evidence/stage2-forest-canopy-20261029/player-18523773293c4f789fc12e21d8fb7c6f/summary.json)：Stand→Bounce实际输入，内容4→2，最多1玩家、原危险区死亡1次完整恢复且死前后同一玩家；保存返回继续run保持，继续输入站稳；Menu后玩家0、内容卸载、进程退出0。没有在Player验证MF上下接缝、两新关完整主路线或全部机关，Editor限定证据不扩大为这些Player结论。旧Graphics Ring Buffer警告仍出现，未扩引擎调查，历史AV独立保留。

构建后仅两项目TMP字体及InputSystem预加载项发生已知变化；先保存生成后副本，再从本轮精确备份恢复，[恢复记录](evidence/stage2-forest-canopy-20261029/build-side-effects-restored.json)三项字节匹配，MCP重导入后字体/材质/图集不脏，preloadedAssets=0。没有Git restore、PackageCache写入或全局SaveAssets。构建后只更新新候选三份验收说明文字，运行接线/代码未变；[最终60预设冻结](evidence/stage2-forest-canopy-20261029/final-preset-capture-and-status.json)无错误。

最终[14388文件本轮保护](evidence/stage2-forest-canopy-20261029/acceptance-protection-final.json)及[跨两轮14028文件保护](evidence/stage2-forest-canopy-20261029/protection-final-with-acceptance.json)明确预期差异，旧已通过候选与旧证据不覆盖，34包字体/真实存储保持。原保护回执保留，构建恢复前差异另存protection-before-build-cleanup.json。没有提交、推送、发布、升级或部署。
