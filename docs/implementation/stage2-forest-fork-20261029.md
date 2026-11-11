# 相邻森林分岔候选：Lonely Sticker / Dandelion Bounce（2026-10-29）

> 本组限定验收完成：29/29项选定Editor回执通过、2346采样；三条正式入口完整主路线、两处往返、原危险区恢复及保存继续已有实际证据。R1 Windows构建38.34秒/0错误警告，隔离Player限定加载/恢复/保存继续/Menu清理/退出0通过。两份TMP字体及构建设置已精确还原。旧Ridge八节点32/32证据保持；其余森林/山顶、评级/X及第二阶段整体仍未完成。

本轮使用 `Assets/Game/Development/Windward/LevelAuthoring/ForestFork20261029` 独立候选目录，复制旧八关并新增两份内容，共10节点、9条连接、108份试玩预设。旧八节点目录、原正式三关、Scheme、旧证据不覆盖；不运行WindwardFormalAssembly、不升级/部署包或模板、不提交/推送/发布。

实际目标为 `C:/Users/wuyu/My/Windward`、`Windward@14c64878d656e2e5`、Unity6000.5.4f1。观察器修订前保护15893份文件于 `.utmp/stage2-forest-ridge-observer-20261029`；新候选制作后、运行组开始前再次保护16627份文件及字体/ProjectSettings实际未提交字节于 `.utmp/stage2-forest-fork-acceptance-20261029`。

## 本组定向验收最终结果

[Editor汇总](evidence/stage2-forest-fork-20261029/runtime-summary.json)为29/29项选定通过、2346采样，46份实际尝试均保留，其中17份失败没有删除或改写。每项选定回执同时要求正式停止清理完成、无清理错误、返回无未保存修改的B02现场；入口状态、局部机制、完整路线分别记录。

| 真实完整路线（Ready到达态） | 连续输入时长 / 采样 | 实际终点与所有权 |
| --- | --- | --- |
| Lonely正式底口→原中央贴纸柱顶 | 4.24秒 / 92 | 原中层台阶、两次墙跳及1次已实现空中挥旗，贴纸实际拾取/保存；同一player/run，健康100、死亡/恢复0、镜头偏差0、BGM一次 |
| Flying新上口→Lonely→同一原柱顶 | 6.03秒 / 190 | 先上行/原检查点，再连续攀登/拾取，跨界1、加载4/卸载2，终点保留2份内容；同一player/run，健康100、死亡/恢复0 |
| Dandelion正式左口→原右上支撑 | 8.53秒 / 275 | 原1225952782与1202079908蒲公英实际弹射、中间空中挥旗/下层风区/原右墙跳/终点空中挥旗，累计3挥旗；同一player/run，健康100、死亡/恢复0、镜头偏差0、BGM一次 |

详见[路线与恢复抽取](evidence/stage2-forest-fork-20261029/routes-and-recovery-selected.json)。两处往返均跨界2次，加载6/卸载2，无重启Gameplay；Flying↔Dandelion使用实际跳跃通过原横缝，没有改横缝地形。Lonely返回口的两格规范化见下文。两份检查点均实际原危险区死亡1次/通知1次/恢复1次，再正式返回/继续并保持run：Lonely借邻居Flying原1846579254危险区，Dandelion使用原1260924241危险区；正式返回/继续可重新创建玩家，不能把该过程说成所有时点都是同一玩家。全部危险区逐条死亡未覆盖。

12种正式单关挥旗状态、原塌陷平台完整周期、六蒲公英逐一实际弹射、贴纸7去重/保存继续、停止/准备取消均有选定通过回执。Wind-D实际记录到313498079/584422933/1202079908/1332977773/1070059494五株进入风区，并对1332977773验证“离风但占据仍禁用→净空恢复”；不是六株逐一占据恢复全覆盖。[原三态轨迹影响检查](evidence/stage2-forest-fork-20261029/ability-trace-seam-impact.json)确认Lonely三态的最大x154.64加玩家半宽仍远离新缺口x157，因而不重复整组已通过状态。

输入修订只作用于本组Editor观察器：以真实位置、支撑/墙接触和连续停稳条件推进；修正柱底过早横移、缺少新起跳边沿、中间蒲公英侧向误触发、终点原右墙跳和错误使用FlagJumpCount判断空中挥旗等失败。实际空中挥旗由GeneratedCount证明；没有改玩家位置/速度/健康、能力数值或原机关/危险区，也未自动赋予所需能力。最后C#修订主动MCP编译并确认MVID `6fc0d1e5-28bd-4254-8fb6-d7788db3ee2b`加载，非编译/更新、scriptCompilationFailed=false，随后Console错误/警告0。原R4未用字段警告修正后才Play，原回执保留。各尝试归档准确driver源码。

[独立Windows构建](evidence/stage2-forest-fork-20261029/build-result-r1.json)R1成功：38.34秒、275.37 MB、错误/警告0，输出 `Builds/Windows64/Stage2-ForestFork-R1-20261029/Windward.exe`，显式18场景列表，项目原登记构建场景不变。[隔离Player](evidence/stage2-forest-fork-20261029/player-8d4022f289814d7584743c6412b45241/summary.json)实际首次加载Flying，进入Dandelion后内容4→2、最多1玩家、死亡1次并在原D检查点恢复；同一玩家保持到恢复，保存继续保持run，Menu玩家清理为0，进程退出0。Lonely在该原生样本仅作为初始邻居加载/卸载，没有宣称Player独立攀登；三条完整路线为Editor验证。[四张隐藏截图](evidence/stage2-forest-fork-20261029/native-image-scope.json)均黑帧，不作视觉通过，历史原生AV另留，不扩大调查。

构建后只更新Fork的Flying/Lonely/Dandelion制作描述中的验收文字和挑战依据，备份在本组descriptions-before-final；运行场景/配置不变，不自动推导评级或所需能力。图仍固定100%、12槽、等比含背景预览，旧长段版型保持。后文制作/等待/失败段保留其发生时点，以本节最终范围为准。

## 旧辅助尾项闭合

旧Carrier-F脚本曾在原危险区失败，还会在未到空间目标时因计时到期推进。R10只为该辅助用例增加独立输入计划：更早转入原下层净空，空间目标未达即超时失败；旧完整路线的计划保持原字节，未改玩家、地形、危险区、机关参数或运行代码。

[连续两次实际通过](evidence/stage2-forest-ridge-observer-20261029/carrier-two-consecutive-passes.json)：7.77/7.84秒、240/209采样，实际受风与登乘、健康100、死亡/恢复0、最多1玩家、镜头偏差0并正式清理。原失败保留；旧Ridge[运行汇总](evidence/stage2-forest-ridge-20261029/runtime-summary.json)现为32/32选定通过、2793采样，不扩大到全量森林/山顶。R10编译MVID为 `d5a89338-03df-4a7d-902c-92101a6b3305`，六条既有包空Editor asmdef诊断及MCP连接警告保存在[原始Console](evidence/stage2-forest-ridge-observer-20261029/console-after-compile-r10.json)，新程序集成功加载后再读取Console0并Play。

## 新两关内容和真实接口

| 小关 | 稳定roomId | 原内容范围 |
| --- | --- | --- |
| Lonely Sticker | wwr-forest-ec85df5390f4b76a | 原10地图、秘密墙、原单向支撑、原检查点和forest-sticker-7；没有虚构本关危险区 |
| Dandelion Bounce | wwr-forest-9e2f1d664212f5a5 | 原10地图、六蒲公英及独立风探头、原塌陷平台及探头、秘密墙、原检查点和三条完整危险区 |

[只读源探针](evidence/stage2-forest-fork-20261029/source-probe.json)记录实际镜头检测框、原碰撞、机关及危险区范围；[内容创建](evidence/stage2-forest-fork-20261029/content-created.json)记录41源根与两检查点恢复点旧新位置。[20地图/41源根对照](evidence/stage2-forest-fork-20261029/normalized-content-proof.json)和[27个脚本组件配置/引用对照](evidence/stage2-forest-fork-20261029/reference-proof.json)无差异，跨场景直接引用0；检查点仅按声明调整恢复点，源触发器不动。

[旧八关副本对照](evidence/stage2-forest-fork-20261029/old-eight-content-copy-proof.json)确认源根/地图/物理几何/启用状态/检查点保持，包括旧Stand和Sticker已经规范化的接缝。仅Fork副本的Flying增加新两口及相应镜头检测边，静态镜头姿态和内部内容保持。

| 连接候选 | 原通路 → 固定区段/锚点 | 合法关内出生点与变更 |
| --- | --- | --- |
| Flying.Top/1 ↔ Lonely.Bottom/1 | 原上行开口x[157,161] → 锚点(159,94.75)，4×1触发区 | Flying(155,90.66)，Lonely(154.64,97.66)；Flying检测上边93→94.75，Lonely下边96→94.75 |
| Flying.Right/1 ↔ Dandelion.Left/1 | 原横口y[87.75,91.75] → 锚点(171,89.75)，1×4触发区 | Flying(169.5,88.66)，Dandelion(175.5,89.66)，后者在原上一级台阶并留已有挥旗反冲余量；Flying检测右边170.25→171，Dandelion左边171.75→171 |

两处现均实际往返通过；Lonely原四块单向支撑中，仅世界x[157,159]两块在本Fork副本按实测负例规范化，原身份保留，其余支撑不变。失败及旧新格位映射完整保留。**Lonely右侧下行口此前未通过，不在本图把它接到Dandelion。**

检查点恢复点仅为：Lonely(154.64,98.5)→(154.64,97.66)；Dandelion(172.99,88.46)→(172.99,88.66)。稳定ID、原触发器形状、原地图/机关/奖励身份保持。详见[实际端口与检测框映射](evidence/stage2-forest-fork-20261029/interface-wiring.json)。

## 制作验证与编排

- [24份新增入口Edit预检](evidence/stage2-forest-fork-20261029/preflight.json)错误0，覆盖四入口×单关/邻接×Locked/Ready/Spent；[两检查点Edit预检](evidence/stage2-forest-fork-20261029/checkpoint-preflight.json)错误0。
- [108预设冻结及图检查](evidence/stage2-forest-fork-20261029/graph-and-capture.json)通过：10节点、9连接、18启用端口，每节点仍显式12槽；运行图/描述副本独立，所有游戏放置原点保持零。
- [两张预览](evidence/stage2-forest-fork-20261029/previews.json)均720×414、NPOT None，已实际查看，使用唯一正式宿主的原背景；画布固定100%，新两关1×1，旧长段版型保持。未据Tile数、名称或顺序评级，也未自动推导所需能力。
- 制作器经MCP显式编译，确认新类型加载、MVID `119d7e9e-3bc4-45bc-8333-0adcf74214e5`、非编译/更新且scriptCompilationFailed=false，随后Console0，见[编译回执](evidence/stage2-forest-fork-20261029/compiled-builder.json)。批量预设请求返回不完整后，查询实际108/108/108及回执完成，未重复创建。
- 新观察器已主动编译、MVID `5e6025dd-0ecf-4a0e-b9f2-4f587e51e070`加载并读Console0后进入Play。[局部起点预检](evidence/stage2-forest-fork-20261029/local-start-preflight.json)为8处通过、Platform-D一处碰撞重叠，后者暂不运行，不能删除校验或移运行对象掩盖。

## 已授权的运行范围与当前边界

[用户授权](evidence/stage2-forest-fork-20261029/authorization.json)为本组新的30—45分钟定向验收，输入/返回口修复时间不确定：

1. 四个新入口12种单关挥旗状态；Flying↔Lonely、Flying↔Dandelion真实往返、邻居增卸载和唯一会话/玩家/镜头/BGM。
2. 两新检查点实际死亡恢复与保存继续；Lonely无自有危险区，明确由邻接返回Flying原危险区触发，不新增或搬移危险区。
3. 原塌陷平台完整周期、六蒲公英实际弹射与风中禁用/净空恢复、原贴纸7合法起点拾取/去重。局部机关不替代完整路线。
4. Lonely正式底口到贴纸中央上平台、Flying新上口接入Lonely后继续同路线、Dandelion正式左口到原右上支撑三条连续完整路线。不得死亡/恢复/重启或中途改玩家位置/速度。
5. 正式停止/准备取消清理、新隔离Windows构建和选定Player加载/恢复/保存继续/Menu清理/退出；Editor主路线与Player选定范围分别记录。

截至本节制作时点，首项新入口测试曾被弹窗阻塞，用户处理后查询确认同一实例的原操作正在进入Play；未重复提交。新两关尚无整体运行结论，后续逐项按原始editor-* / player-*与汇总续记，不继承旧Ridge通过。

<!-- FORK:ACTUAL:BEGIN -->
本轮实际回执：Editor选定29/29项通过，2346采样；本组选定未完成项：无。原失败保留，须同时满足正式清理才计通过。
<!-- FORK:ACTUAL:END -->

## 本轮运行增量与接口修订（过程时点，现已闭合）

首组12个入口挥旗状态均实际通过，见 `editor-081abeda0b84492eaeb28ae86f0ab6d5`。第二组13项中11项通过，见 `editor-c1f3de94e4c54f13a2979af85151c5af`：Dandelion原危险区死亡/完整恢复并保存继续、原塌陷平台完整周期、六株原蒲公英逐一实际弹射、风中禁用/风离开但占据时仍禁用/净空后恢复、Lonely贴纸7原位拾取/去重/保存继续、准备取消清理。局部起点不替代完整路线。风区实际涉及的源ID以Wind-D原回执为准，不把一株占据校验扩写为六株逐一占据校验。

Platform-D初始局部起点(179.5,89.66)与原地形碰撞，保留[初始预检](evidence/stage2-forest-fork-20261029/local-start-preflight.json)；[实际碰撞探针](evidence/stage2-forest-fork-20261029/platform-local-overlap-diagnostic.json)确认(180,89.66)合法后，只修改测试起点，再预检通过和运行。未删校验、未移动运行对象或原地形。

F-L实际上行触发Lonely检查点成功，但返回在原单向桥落稳受阻；F-D持续向右输入停在x170.484，未跨界。两项失败均保留，不算双向通过。[原接缝碰撞探针](evidence/stage2-forest-fork-20261029/east-seam-collision-probe.json)保留Flying/Dandelion原几何，先用实际跳跃复验横缝，不据失败删除地形。

Lonely仅在新Fork内容中规范化两格单向桥：(-14,-11,0)、(-13,-11,0)从原Tile→空，对应生成支撑根active true→false，形成世界x[157,159]回落口；x[159,161]原上行支撑、全部根身份、底口合法出生(154.64,97.66)、锚点(159,94.75)、触发区和检查点保持。修改前场景/描述字节独立备份，见[旧新映射](evidence/stage2-forest-fork-20261029/return-seam-r3.json)。[修订后内容精确对照](evidence/stage2-forest-fork-20261029/normalized-content-proof-r3.json)仅豁免声明的两Tile/两active差异，其余41根20地图/形状/Prefab/配置保持，errors=[]。旧Ridge与源森林不动。

修订观察器经MCP显式请求编译，新MVID `7c60c2e2-bfa1-45f4-a37e-a5f08f457bc5`已加载，非编译/更新、scriptCompilationFailed=false，随后Console错误/警告0；[四项直接受影响入口预检及编译证据](evidence/stage2-forest-fork-20261029/compiled-and-seam-preflight-r3.json)无错误。Lonely更新预览720×414、含原宿主背景、NPOT None，已实际查看，旧图保留。六项剩余用例请求已提交至 `editor-35a3143951764bb4b941a9388999031c`，状态被MCP ping无响应阻塞；按每次至少30秒完成10次有界重连后仍未恢复，尚无该组运行回执，已停止依赖MCP操作并等待用户确认现场；未重复启动。详见[重连记录](evidence/stage2-forest-fork-20261029/mcp-start-reconnect-exhausted-r3.json)。新Windows构建和选定Player尚未执行。

### 字体恢复与最终保护

两份项目TMP字体此前在构建前发生字节变化，变化副本已保留，未归因于构建；确认原六项已停止且B02空闲后，从本组精确未提交字节备份还原，并MCP刷新，见[精确还原](evidence/stage2-forest-fork-20261029/prebuild-font-restore-r4.json)。之后构建未再改变字体；仅已知preloadedAssets设置有副作用，已从本组备份精确还原，见[构建设置还原](evidence/stage2-forest-fork-20261029/build-side-effects-restored.json)。

[16627份基线最终保护检查](evidence/stage2-forest-fork-20261029/protection-acceptance.json)确认原正式场景/旧候选/旧原始证据无变化、34份包字体源无变化、真实存储无变化，意外变化0。允许变化限定为本Fork Lonely两格内容与三个制作描述的验收文字、当前主工作文档/实施索引；没有回退其他未提交修改。最终Unity现场及字体源资产状态见[交接现场](evidence/stage2-forest-fork-20261029/final-editor-state.json)：干净B02、非Play/试玩/清理/编译/更新、scriptCompilationFailed=false、timeScale1、运行玩家0，无测试键盘。原B02保留1个IsRunning=false的制作玩家，不为凑对象数删除。TMP字体/材质/图集源资产dirty为0；唯一dirty是LiberationSans.ttf导入的NotEditable原生Font Texture对象，源字节不变，未清标记掩盖。

## E/W实际状态

| 项目 | 当前范围 |
| --- | --- |
| E05-R1 | 源归属与接口继续补齐，仍部分 |
| E05-R2 | 旧样板保持；本组两处真实往返、两新独立单关/连续组合路线及恢复限定通过 |
| E05-R3 / W19 | 十节点候选新增两关已完成本组限定验证；原三关逐小关全覆盖未完成 |
| E05-R4 / W20 | 固定100%图、真实槽位及含背景等比预览保持；评级/X未完成 |
| W21 | 本组29项选定Editor、R1构建/限定Player及保护闭环通过；全范围W21仍未整体签收 |

第二阶段整体未签收，第三阶段不启动。保持既有包/模板，历史原生AV独立保留，不扩大引擎调查。
