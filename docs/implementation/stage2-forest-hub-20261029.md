# 相邻森林枢纽候选：Rest / Crossroad（2026-10-29）

<!-- HUB:ACTUAL:BEGIN -->
本组选定Editor已通过28/28项、2276采样；选定未完成项：无。限定Player通过2次，构建以本组独立回执为准。
<!-- HUB:ACTUAL:END -->

> 本组已授权范围完成：28/28选定Editor、三条连续完整路线、R1/R2 Windows构建及各自限定Player通过。41次Editor实际尝试中的13次失败与2次Player输入失败原样保留。旧ForestFork十节点及证据保持。Crossroad自身危险区恢复和其他分支未覆盖；原三主题全部覆盖、评级/X及第二阶段整体仍未完成。

## 三主题覆盖与后续顺序

| 主题 | 当前实际状态 | 后续安排 |
| --- | --- | --- |
| 序章 | A—D独立小关/相邻组合已有通过证据，原正式场景保留 | 保持该范围，整体编排/评级/X时纳入回归 |
| 森林 | 上轮十节点限定验收通过，本轮接续Rest/Crossroad为十二节点候选 | 本组限定通过；继续原相邻分支和剩余有效镜头段；不按源名称自动计最终关数 |
| 山顶 | 原正式场景和S7等旧整关证据保留，尚未完成本阶段独立小关重现 | 森林覆盖后逐有效镜头段制作、接口规范化、单关/邻接/恢复和构建验证 |

原三主题逐小关覆盖仍是E05-R3/W19完成条件。逐关评级、插入已有机制X和组合回归在对应步骤落实，D14未确定前不自动评级。第二阶段整体未签收，第三阶段不启动。

## 现场与保护

目标 `C:/Users/wuyu/My/Windward` / `Windward@14c64878d656e2e5` / Unity6000.5.4f1，Ember0.24.3、platformer-2d活动身份保持。起始干净B02、非Play/试玩、无脏场景，上一轮MVID确认。新基线保护16884份现有文件，位于 `.utmp/stage2-forest-hub-20261029`，另备份WindwardFlow源码、项目字体和ProjectSettings实际未提交字节，记录Git现场。所有新资产只写 `Assets/Game/Development/Windward/LevelAuthoring/ForestHub20261029`；旧十节点目录、旧原始证据、原三关及GUID、认可Scheme不动。无升级/部署、FormalAssembly重放、提交/推送/发布。

## 两份新独立内容与来源

| 小关 | 稳定roomId | 原内容与边界 |
| --- | --- | --- |
| Rest | wwr-forest-d25d19083cfa2aee | 原17根、秘密视觉/单向支撑/检查点；连接框(203,94.75,40,23)，1×1版型；无虚构危险区 |
| Crossroad | wwr-forest-ace469229fdc7fa9 | 原32根、两蒲公英/两塌陷平台/贴纸12/检查点；同一跟随镜头60单位高长段，连接框(203,117.75,40,60)，1×3版型，不拆成3关 |

[只读源探针](evidence/stage2-forest-hub-20261029/source-probe.json)、[创建映射](evidence/stage2-forest-hub-20261029/content-created.json)、[接缝前源对照](evidence/stage2-forest-hub-20261029/source-content-before-seams.json)及[规范化后精确差异对照](evidence/stage2-forest-hub-20261029/normalized-content-proof.json)：共49源根、18地图，声明差异外errors=[]，Grid/Anchor/单格颜色矩阵/排序/Prefab及碰撞几何保持。

[十关副本最终对照](evidence/stage2-forest-hub-20261029/old-ten-content-copy-proof-final.json)无错误，包括上轮已规范化接缝/原机关/检查点。只在本Hub副本Dandelion内容根增加Top端口及检测边，原内部地图/检查点/旧左口保持。

Crossroad初次制作漏接原宿主中的限制器PolygonCollider2D边界，源对照明确报UnassignedReferenceException，见[初始失败](evidence/stage2-forest-hub-20261029/content-proof-first-failure.json)。参照已有Mushroom Forest接线，将原边界同形复制为内容根子物并显式引用，见[修复](evidence/stage2-forest-hub-20261029/follow-confiner-repair.json)；对照包含Polygon各路径，归属/形状无差异，未删校验或改镜头姿态。[17脚本配置/引用最终对照](evidence/stage2-forest-hub-20261029/reference-proof-final.json)无错误、无跨场景直接引用。

两处原安全区继续由唯一宿主持有，不复制进内容，不增加计时所有者；[共享区域接线](evidence/stage2-forest-hub-20261029/shared-safe-regions.json)确认原RegionID/形状及PlayerRegionTracker引用同属宿主。

## 实际接口规范化候选

| 连接 | 原通道→固定槽/锚点 | 出生、恢复与调整范围 |
| --- | --- | --- |
| Dandelion.Top/1 ↔ Rest.Bottom/1 | x[205,209] → (207,94.75)，4×1触发区 | D(207.5,86.66)在原右上支撑；Rest(211.5,97.66)在原右侧实体地面，留已有挥旗反冲余量；检测D上边93→94.75、Rest下边96→94.75 |
| Rest.Top/1 ↔ Crossroad.Bottom/1 | x[223,229] → (226,117.75)，6×1触发区 | Rest(228.5,113.66)原上行支撑，Crossroad(226,120.66)原保留平台/安全区；检测Rest上边116→117.75、Crossroad下边119.000244→117.75 |

原单向支撑覆盖整个纵向连接口，本候选保留上行落脚/检查点平台并预留两格返回缺口：[旧新Tile/支撑映射](evidence/stage2-forest-hub-20261029/return-seams.json)。Rest清除(-18,-11)/(-17,-11)两Tile并停用对应源支撑，回落x[205,207]；Crossroad清除(0,-10)/(1,-10)两Tile并停用对应源支撑，回落x[223,225]。根身份保留，修改前场景备份在seams-before，其他地图和内部几何不动。两条连接的真实往返现均已通过，见下方选定运行回执。

检查点恢复点：Rest(207,100.75)→(207.5,96.66)，落在保留原支撑且位于原安全区；Crossroad(226,120.75)→(226,120.66)。稳定ID、原触发器不动。详见[端口与检测框映射](evidence/stage2-forest-hub-20261029/interface-wiring.json)。

## 制作与运行准备结果

- [24份新增入口Edit预检](evidence/stage2-forest-hub-20261029/preflight.json)、[2检查点](evidence/stage2-forest-hub-20261029/checkpoint-preflight.json)、[6处合法局部起点/路线终点](evidence/stage2-forest-hub-20261029/local-start-preflight.json)均错误0。
- [图及冻结](evidence/stage2-forest-hub-20261029/graph-and-capture.json)：12节点、11连接、22启用端口，全部显式12槽、世界原点0，132/132预设捕获通过；唯一Scheme GUID为807358c2f40ab52499be6a6d8ec41ba6。所需能力与到达态分开，未评级。
- [两份等比含背景预览](evidence/stage2-forest-hub-20261029/previews.json)已实际查看，Rest720×414、Crossroad720×1080，NPOT None。画布保持固定100%，版型不缩放游戏内容。
- 制作器与每批观察器修复均主动MCP请求编译并验证新程序集。最终观察器MVID `7e9603d6-2cce-4afb-a5d4-8cb3a3e52a0b`、非编译更新、scriptCompilationFailed=false，随后Console0再Play。见[最终观察器编译](evidence/stage2-forest-hub-20261029/compiled-observer-r8.json)。R5曾有一条MCP WebSocket接收警告，后续请求与编译正常；未将传输警告写成编译错误或产品错误。
- 创建接线返回不完整时查询原任务，确认132/132/132及接线回执完成，未重建。首项入口试玩被弹窗阻塞（具体文字未记录），用户处理后确认同一请求进入Play，未重复启动。

## 已授权范围与限制

### 首轮输入负例（保留原回执）

`editor-f2960b1112ca4428b6733941d6cc1955` 的两处往返、两检查点保存继续及两塌陷平台已取得通过回执。Safe-R/ Safe-C 首轮均实际观察到区内暂停、离开后计时，但返回控制过冲进入接口缺口，分别超时和完成断言失败；这些回执不计通过。Death-R 首轮从 Rest 返回 Dandelion 后卡在原蒲公英/台阶附近，未触达危险区而超时，也不计死亡恢复通过。先等待同批清理完成，再调整仅 Editor 输入计划重试；不修改玩家位置、速度、生命或地形，不删除失败轨迹。

[明确授权](evidence/stage2-forest-hub-20261029/authorization.json)：本组预计35—50分钟，输入/修复耗时不确定，仅两新关及声明Dandelion邻居；四新入口12态、两处真实往返/增卸载、两检查点保存继续、两安全区实际出入计时、Rest借Dandelion原危险区死亡恢复、两平台/两蒲公英/贴纸12、三条连续完整选定路线与同一跟随镜头移动、停止取消及新Windows/限定Player。

Crossroad没有自有原危险区，沿原底口返回又会激活Rest检查点；因此本组不把Rest恢复冒称Crossroad自身死亡恢复。此项待原危险区所属邻关接通后再验。其余Crossroad分支/顶部、其他森林/山顶、评级/X、新能力与第三阶段正式解锁持久化不纳入本组。

## 本组选定 Editor 验收结果

[按正常清理筛选的汇总](evidence/stage2-forest-hub-20261029/runtime-summary.json)和[实测值/全部失败索引](evidence/stage2-forest-hub-20261029/selected-facts.json)：28/28选定项、2,276采样；实际41次尝试，13次失败全部保留。只选取passed且Play/Trial/清理均结束、无清理错误和脏场景的回执。观察器按真实虚拟键盘输入驱动，未写玩家位置、速度、生命，未重启游戏会话来完成连续路线。

| 范围 | 实际结果 |
| --- | --- |
| 四新入口12态 | Dandelion.Top、Rest.Bottom/Top、Crossroad.Bottom各Locked/Ready/Spent，单关只加载自身；所需能力与已解锁状态分离 |
| Dandelion↔Rest | 12.0113秒、114采样、2次越口；Load5/Unload1；同玩家/Run、健康100，无死亡/恢复/镜头失配 |
| Rest↔Crossroad | 2.7209秒、74采样、2次越口；Load4/Unload1；同玩家/Run、健康100，无死亡/恢复/镜头失配 |
| 两检查点保存继续 | 分别恢复到稳定ID对应的原支撑；唯一玩家，Run保持 |
| 两安全区 | 区内暂停→实际离开后增长→返回稳定落地再暂停，均直接观察Clock计数/区域/阶段 |
| Rest原危险区恢复 | 实触Dandelion的`forest/2007632137/danger-9159914072777334422`；1死亡震动/1恢复，回Rest检查点；随后正式返回/继续，Run保持，最终(207.56,96.64)健康100落地 |
| 原机关与拾取 | 两塌陷平台均完成Counting→Hidden→WaitingForClearance→Ready并落地；两原蒲公英各实际触发；原贴纸12在合法局部起点跳跃拾取，重复拒绝，保存继续后进度/背包各唯一1份 |
| Rest底口→原上端支撑 | 8.5302秒、215采样，终点(228.515,113.64)；同玩家/Run，健康100，无死亡/恢复/失配 |
| 同路线→邻接Crossroad | 8.6966秒、203采样，终点(228.185,120.64)，自然激活Crossroad原检查点；Load3/Unload1、内容3→2，同玩家/Run且无死亡/恢复/失配 |
| Crossroad底口→原右支撑 | 10.3179秒、251采样，终点(241.621,147.640)在原[238,243]支撑；原下层塌陷平台实际Counting/Hidden，3次已有空中挥旗，同玩家/Run，健康100、无死亡/恢复/失配 |
| 同一跟随镜头 | 只在Crossroad选中满0.75秒、实际Follow玩家且无死亡/复生时计量；镜头Y128.998→153.263（24.265），玩家Y120.64→149.608（28.968）；不把初始混合或震动计作跟随路线通过 |
| 停止/取消 | 逐项正式停止清理通过；Cancel在正式入口加载期间取消，无残余试玩所有者 |

后续输入修复包括：Play域重载后的观察器初始化、返回缺口前制动/稳定落地、蒲公英上方落点、危险区接近时用已有风场、完整路线靠墙/松键/持键与挥旗衔接。仅Editor计划变化，未据此修改正式手感/危险区/地形或降低终点与无死亡门槛。早期R2回执中的默认零跟随统计不作为跟随证据，跟随结论只取最终R8完整路线。

## 独立构建及限定 Player

[R1构建](evidence/stage2-forest-hub-20261029/build-r1.json)：Windows64 Development，69.432989秒、275.58MB、错误0/警告0；[显式20场景](evidence/stage2-forest-hub-20261029/build-scenes.json)，原EditorBuildSettings场景列表未改。输出`Builds/Windows64/Stage2-ForestHub-R1-20261029/Windward.exe`。构建引导为本候选独立副本，仅命令行启用。

[构建副作用精确还原](evidence/stage2-forest-hub-20261029/build-side-effects-restored.json)：仅ProjectSettings的已知preloadedAssets变动，按本轮脏工作区备份字节还原；本次两项目字体源文件无字节变动。R1限定Player选定通过回执为[player-1671fb2aa30344479c9f112720fbb8bb](evidence/stage2-forest-hub-20261029/player-1671fb2aa30344479c9f112720fbb8bb/summary.json)。限定Player的实际尝试和通过状态见顶部汇总；首次落到原检查点右侧、第二次输入对齐偏移均未满足选定断言，失败/退出0记录保留，不将它们冒称通过。完整三路线与跟随镜头仍属Editor验收范围，不外推Player全路线或Crossroad自身危险区恢复。

## E/W实际状态

| 项目 | 当前结论 |
| --- | --- |
| E05-R1 | 继续补齐源归属与接口，仍部分 |
| E05-R2 | 旧样板/旧十节点限定通过保持；本组两新接口与28项选定Editor验收通过 |
| E05-R3 / W19 | 新Rest/Crossroad独立内容制作完成，十二节点候选；原三主题逐小关全覆盖未完成 |
| E05-R4 / W20 | 固定100%图、12槽、含背景等比预览保持；分级/X未完成 |
| W21 | 本组选定Editor28/28、R1/R2 Windows构建及各自限定Player通过；全主题/全分支未签收 |

第二阶段整体未签收，第三阶段不启动。


## 最终资源、构建与保护

图卡已写回真实挑战依据、所需已有挥旗和本组通过/未覆盖状态，[制作信息同步](evidence/stage2-forest-hub-20261029/authoring-status-sync.json)及[逐字段字节对照](evidence/stage2-forest-hub-20261029/authoring-status-byte-proof.json)确认只改说明/状态/需求标签；身份、端口、几何、评级和解锁预设保持，132份捕获通过，不自动授予能力。首次对照脚本未取EditorJson的MonoBehaviour外层而中断，核对原备份差异后修正；不是内容或运行时失败。

为覆盖最终制作信息，另建[R2 Windows](evidence/stage2-forest-hub-20261029/build-r2.json)：107.720220秒、275.58MB、错误0、警告2。[BuildReport原始警告](evidence/stage2-forest-hub-20261029/build-r2-messages.json)均为MCP WebSocket保活/关闭警告；首次断连后间隔30秒第1次重连恢复，查询原job完成，未重复构建。输出`Builds/Windows64/Stage2-ForestHub-R2-20261029/Windward.exe`，R1保持。

[R2限定Player](evidence/stage2-forest-hub-20261029/player-e380cc805dcf42228eb7afb59ed96f45/summary.json)：Rest上口→Crossroad原检查点，内容3→2、玩家唯一、越口保持同玩家/Run、无死亡/roomError；正式返回并继续后Crossroad落地，同Run；返回Menu玩家0、退出0。R1/R2是同一限定原生场景的两个资源版本，不能计作两套新关卡覆盖；隐藏截图不作为视觉签收。完整三路线的范围仍为Editor。

[R2设置还原](evidence/stage2-forest-hub-20261029/build-r2-side-effects-restored.json)及[项目字体最终字节](evidence/stage2-forest-hub-20261029/project-font-final.json)确认按本轮脏工作区精确恢复。[最终保护](evidence/stage2-forest-hub-20261029/protection-acceptance.json)：16884份既有文件中16882份未变，只有主工作文档和实施README两份授权更新；unexpected=[]，旧正式场景/候选/证据无变化，34份包字体、真实存储保持。

[最终Unity现场](evidence/stage2-forest-hub-20261029/final-editor-state-r2.json)：最新已验证MVID仍加载；非Play/切换/编译/导入、无编译失败、无Trial/清理，运行时玩家0，仅原B02编辑用玩家（Context为空），物理Keyboard一份。B02与图资产均无脏标记；图为本Hub、缩放(1,1,1)，Rest实际约270×270、Crossroad约270×810。两项目TMP字体源/材质/Atlas无脏标记；仅6个原生TTF导入Font Texture保留NotEditable内存脏标记，文件字节未变，未清标记掩盖。最终Console为0错误和上述2条已留档传输警告。

未覆盖：Crossroad自身检查点死亡恢复、其余原分支/顶部、剩余森林/山顶独立内容、全部危险区逐条恢复、评级标尺/具体评级、已有机制X及A→X→B、全主题组合验收。E05-R1/R3仍部分，E05-R2本组限定通过，E05-R4/W20及W19/W21整体未签收。沿用B03/字体保护/本地退出适用证据，未扩展原生AV调查。
