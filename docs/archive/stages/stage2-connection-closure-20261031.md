> **历史用途与当前入口校正 · 2026-11-11**
> 本页是旧独立候选的制作/预检与暂停矩阵，候选资源已在后续批准清理中处理。正式32房路线后来已采用；不恢复ConnectionClosure副本、旧25项测试或复制/Wire脚本，不把旧评级/X规划自动升级为当前任务。
> 当前操作见[规范与操作入口](../../implementation/current-workflows.md)，阶段结论/待办见[历史对账](../../implementation/stage-history-and-open-items.md)。下方原文完整保留，原“当前/下一步/等待”仅表示记录时点。

# 三主题候选：补边、步行接缝与章节转换

用户2026-10-31授权接续：先接通Platformless↔Wind，处理山顶首接口步行卡边，再落实三主题章节转换方案；保留既有候选和通过证据。新候选制作接线、MCP编译和短Edit预检已完成，用户随后明确“先保留候选，暂不运行长测试”；本组25项定向验收、新Windows构建及限定Player均暂缓，未启动本组Play、构建或Player。

## 当前进度与证据适用范围

| 候选/工作 | 制作范围 | 已确认 | 运行/构建状态 |
| --- | --- | --- | --- |
| AllThemes20261030 | 序章4＋森林18＋山顶10；402外围槽、32默认点、30空间连接、192试玩预设 | 原版本92项Editor通过并清理；Windows成功，三主题限定Player退出均0；字体/设置保护完成 | 该批已完成，见[收尾与证据](../../implementation/stage2-all-theme-migration-20261030.md) |
| ConnectionClosure20261031 | 保留32个roomId；森林新增1连接，空间连接共31；另有3条章节边、6份章节/局部出口入口，候选配置共198 | 制作接线、主动MCP编译R4、14入口预检、两个竖口出生点及源差异核对通过 | 用户暂缓25项定向运行、新Windows及限定Player；当前0项运行通过 |
| 阶段2整体 | E05-R1—R4、W19—W21 | 当前覆盖与历史样板分批保留 | 未整体签收；评级刻度/逐关评级、X及A→X→B、全内部路线与正式采用仍未完成 |

402个外围槽不等于全部启用，31个空间连接不等于已通过31组。章节边不计入同坐标空间邻接。旧92项与旧构建绑定其原内容/程序集版本，不能自动覆盖新候选或本轮共享C#修改；“静态预检通过”也不代表实际步行、竖口或章节事务通过。

用户暂缓决定见[原文记录](../../implementation/evidence/stage2-connection-closure-20261031/run-decision-20261031.json)。此处“收束”指进度和接续记录整理，不是运行验收签收。

最新主动MCP编译R4确认Editor `452d5333-ba11-451a-8957-10f558e8bf98` / Runtime `1648cb82-6569-4aa7-bdba-df8834b96bb9`加载，编译/导入结束，随后Console错误/警告均0。R2输入Key命名冲突、R3窗口API调用编译失败及各自修订保留，没有在失败期间启动Play。[编译证据](../../implementation/evidence/stage2-connection-closure-20261031/compile-r4.json)。

[预检R2](../../implementation/evidence/stage2-connection-closure-20261031/preflight-r2.json)：14份直接相关入口无错误；新增2端口出生点静态支撑通过，三个章节原出口之前均找到合法局部起点。R1序章两项出口资格失败保留，修订通过明确章节路线资格接管，未删除原检查。[源核对](../../implementation/evidence/stage2-connection-closure-20261031/source-proof-r1.json)：334地图、51,423格、75完整危险区、668源根覆盖，无未声明地图/危险区/根差异；相较原51,468格，45格为此前12格接缝与本轮33格竖井差异。局部坡形碰撞盖层与章节门另有独立回执，不计为源对象。

新候选根为`Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031`。从已完成集中验收的AllThemes20261030复制，内部资源分配新GUID并重绑；roomId、源身份、检查点与拾取身份保留。LevelId使用新的`windward-closure-`前缀，避免测试存储与旧候选混淆。本轮前29,226个既有文件的哈希、Git状态、模块与字体备份保存在`.utmp/stage2-connection-closure-20261031`。[复制请求](../../implementation/evidence/stage2-connection-closure-20261031/copy-request.json)不代表编译、接线或运行通过。

## Platformless↔Wind

原候选Platformless顶部边界165.75、Wind底部167.75，原碰撞封边阻断竖直通道；不能仅画连线或换接口编号。只在新副本预留局部竖井X266—268、Y163.75—172.75，逐格记录实际地图变化；原危险区、蘑菇、蒲公英、塌陷、检查点和镜头姿态保留。该项是新增实际局部通路，不伪称原完整通道已恢复。

两侧固定边界对齐Y166.75，Top/1↔Bottom/1；固定外围单元区段X264—270三等分，锚点(267,166.75)，不使用任意逐槽锚点。旧水平接口与宽口坐标保持。候选到达点分别为(265,166.66)/(264,173.66)，必须核对支撑与原上弹蘑菇的实际触发影响；此处静态安全不代表正式单关初态稳定。新增口先做单关、往返和受影响原连接回归；不据局部端口通行签收Platformless全部内部路线。

只读原内容调查见[源接缝](../../implementation/evidence/stage2-connection-closure-20261031/source-seam-survey-r1.json)、[碰撞格](../../implementation/evidence/stage2-connection-closure-20261031/collision-cells-survey-r1.json)及[生成碰撞后落脚调查](../../implementation/evidence/stage2-connection-closure-20261031/generated-floor-survey-r2.json)。早期未生成几何时的落脚调查保留，不能代替最终预检。

## 山顶首接口

原Move with Cloud与Wall and Jump的独立Composite轮廓端点分别为(19.9999714,1.75)/(20,1.74997091)，步行实际受到Wall一侧端面接触；原普通跳往返通过证据按旧内容/代码版本保留。新副本准备静态坡形接缝盖层X17.5—22.5，端部低于原面0.02，中段高于原面最多0.04，覆盖分离轮廓的端面。原Tile、Grid/Anchor、Prefab、危险区和玩家体积/手感不变。该修整属于有明确坐标的实际碰撞几何候选，不能在纯步行往返通过前称作修复；不使用观察器自动跳来签收步行。

## 章节转换方案与候选

主流程保持序章→森林→山顶→完成。章节边由`WindwardChapterRoute`显式引用来源Level、小关与目标Level，区别于要求实际坐标对齐的`WindwardRoomGraph`空间连接。不同主题不强行重叠坐标、不通过普通小关Portal跨世界坐标传送。

`WindwardChapterExit`只接受路线白名单中的章节入口或明确的局部出口测试入口；普通Single/Adjacent试玩预设不触发章节转换。新组件复用`WindwardFlowModule.TransferExitAsync`、`EnterAsync`及原Ending事务，不复制Manager、命中或存储服务。每一章仍使用自己的唯一宿主/背景/BGM，源内容与邻居租约按正式生命周期清理。

普通小关切换保持同一玩家会话；章节转换遵循现有正式关卡交接，可替换宿主和玩家会话，但同一run及产品进度所有权延续，不能同时残留两组玩家/相机/命中所有者。必须实测旧内容清理、新主题表现取得所有权、目标检查点保存/继续以及重复触发去重。

三个Chapter入口从原默认点开始；三个ExitLocal入口只用于合法局部点验证出口，不代表走完全章节。原序章出口位于宿主，仍保留禁用；新D内容在原出口几何处增加明确候选触发器。森林/山顶的旧出口组件仍禁用，在其原对象上增加明确路线组件。详见[章节方案](../../design/editor/windward-chapter-transitions-20261031.md)与[显式来源资格接线](../../implementation/evidence/stage2-connection-closure-20261031/chapter-route-owner-r2.json)。

此为独立候选路线，尚未修改正式主菜单或正式三关的Next。Ready状态仍为明确试玩初态，不构成正式解锁或持久化D10的决定；新能力、评级/X和其他内部路线均不在本轮实现范围。

## 当前E/W与验证门槛

| 项 | 当前实际状态 |
| --- | --- |
| E05-R1 | 上组源核对与92项通过证据保留；本组334地图/75危险区/668源根及33格新增差异核对通过 |
| E05-R2 / R3 / W19 | 新候选已制作接线、主动编译并确认加载；14入口和新口/局部出口Edit预检通过，运行未开始 |
| E05-R4 / W20 | 原尺寸槽和图保持；评级/X未实施 |
| W21 | 本组25项定向Editor用例和新Windows/限定Player矩阵已准备；用户已暂缓，不自动启动，不计本组运行通过 |

[待运行矩阵](../../implementation/evidence/stage2-connection-closure-20261031/targeted-matrix-r1.json)共22项小关/接缝用例和3项章节局部出口事务；[新42场景构建清单R2](../../implementation/evidence/stage2-connection-closure-20261031/build-plan-r2.json)已准备，R1中森林首节点身份误录已保留并按实际图修正。构建输出独立，Player限三主题默认入口加载/保存继续/返回/退出；章节实际转换由Editor组另测，不称作Native章节转换通过。

## 后续接续顺序

1. 保留当前候选和原始回执，不重跑复制、Wire或制作脚本；本组没有活动测试批次。
2. 用户重新明确授权这组长测试后，先核对实际Unity/工作区及最新编译，再按[25项矩阵](../../implementation/evidence/stage2-connection-closure-20261031/targeted-matrix-r1.json)执行新增及直接受影响验证；修复后只复验失败和受影响项。
3. 本组运行通过后使用独立输出进行新Windows及限定Player验证，完成本轮字体/设置还原和完整保护核对；不复用旧包作新通过。
4. 再处理正式路线采纳/旧存档映射、必要的完整内部路线，集中确认D14难度刻度，之后逐关分级、制作已有机制X并验A→X→B。D10正式能力解锁持久化及阶段3新玩法仍不提前展开。

接续状态另存于`.utmp/stage2-connection-closure-20261031/resume-current.json`；待运行矩阵R1是准备时点，是否可运行以最新用户决定为准。本组没有创建`targeted-run-authorization.json`。

按AGENTS引用的验证规范，修改C#后显式请求MCP编译，确认导入、编译/域重载和新程序集加载，随后读Console，再制作/预检及进入Play。候选和具体用例准备好后，就本轮新增的较长定向验收单独取得明确授权；旧三主题长测试授权已执行完，不自动扩大。

没有提交、推送、升级、重部署、修改PackageCache/模板快照或采用正式路线。历史原生退出异常独立保留，不扩大调查。

## 本次文档整理与保护

2026-10-31按用户要求仅整理进度、索引和接续状态，没有改动C#、场景或资产，没有重新请求编译或启动Play/构建。修改前文档和完整Git状态备份于`.utmp/ember-doc-maintenance/connection-closure-20261031`。制作阶段[保护核对](../../implementation/evidence/stage2-connection-closure-20261031/protection-4bd6880c5dd0472ea623a0e528d5c7fa.json)和[运行前字体内存](../../implementation/evidence/stage2-connection-closure-20261031/font-memory-pre-run-r1.json)保留；这两项是运行前证据，不是本组运行后的最终还原回执。

本次文档、链接审计和授权状态核对汇总于[文档整理最终回执](../../implementation/evidence/stage2-connection-closure-20261031/documentation-maintenance-20261031-r2.json)，首轮整理快照另行保留。11份当前项目文档已同步；技能与模板快照各1条既有坏链在范围外保留，不宣称全仓链接全部通过。没有删除历史文档或覆盖原始矩阵/编译/运行报告。
