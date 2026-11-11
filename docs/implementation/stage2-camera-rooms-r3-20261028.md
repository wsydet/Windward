# 镜头小关第三轮：来源核对与四个原关镜头样本

后续归属澄清（2026-10-28）：用户将二维图、邻接加载、分级、十二槽接口及存量微调、到达状态单关试玩明确为Windward专用产品功能，记录后续实施，见[项目方案](../design/editor/windward-room-graph-and-trials.md)。以下运行证据与当时未接通状态保留；不再从这些约束推导“必须先由框架交付整个产品系统”。

2026-10-28，接续[第二轮](stage2-camera-rooms-r2-20261028.md)，任务仍为E05-R1—R4、W19—W21。**本轮补齐668根的来源对照，并执行用户明确允许的4个定向镜头样本；独立小关的正式单关/组合仍未接通，R2未通过，R3未展开，R4未评级或插入X。**

Ember仍0.24.3、platformer-2d仍0.13.0。没有升级、部署、修改业务C#或候选资源、PackageCache、模板快照、Scheme、正式路线、存档schema；没有提交、推送、发布或新构建。沿用Unity MCP技能和AGENTS当前验证规范，只操作实际路径为本工程的Windward实例。本轮Tools方法体和Python是显式验收/审计工具，不是部署到Assets的运行系统。

## 来源核对进展

第二轮668根的来源对照已补齐：640根分别匹配原正式装配计划中的地图、机关、生成支撑、危险区、检查点及原拾取记录；28根为已声明的项目共享宿主角色，没有无法解释来源的根。75条危险区逐条对照实际Box范围与原source AABB，75/75范围及启用状态匹配。

这是**来源核对完成，不是小关归属或E05-R1整体完成**。除A/B已明确处理的2条危险区外，其余73条仍没有被自动指定小关所有者。完整根不裁剪，触发框外的危险区不删除，也不按最近镜头复制。空间重叠/横向投影单独作为审查依据，不能当作最终可玩边界。未改变32个候选身份，也未根据它们批量生成32份场景，最终小关数量仍未定。

- [逐根来源对照](evidence/stage2-camera-rooms-r3-20261028/root-source-closure.json)
- [75危险区与镜头范围审查](evidence/stage2-camera-rooms-r3-20261028/hazard-boundary-review.json)
- [汇总及源计划SHA256](evidence/stage2-camera-rooms-r3-20261028/source-closure-summary.json)
- [本轮正式源场景/GUID与第二轮采集基线一致](evidence/stage2-camera-rooms-r3-20261028/root-inventory-source-validity.json)

## 实际执行范围与方法

项目规范对预计较长测试要求明确授权，本轮预先给出4例及3—5分钟估计，用户回复“允许这4个定向样本”，见[授权范围](evidence/stage2-camera-rooms-r3-20261028/run-authorization.json)。没有因此运行全套测试、扩大为所有镜头或反复重跑死亡样本。

四例均先通过现有Windward适配器Checkpoint预检，0诊断；通过`EmberLevelTrialSession.Start`正式入口进入**原整章场景**，每例使用新绝对隔离存储根。使用已冻结的原方案与原检查点，未在进入后传送、改速度、额外Tick或注入新能力。

每例由独立InputSystem Keyboard提供限定的右移、左移、普通跳跃请求，采样约2.5秒；结束后恢复原输入设备集合并移除测试键盘，通过正式Stop清理，等候恢复编辑后才开始下一例。记录实际玩家/镜头身份、位置、主相机坐标、混合、Follow绑定、BGM启动数、检查点及死亡/复生状态。原始轨迹是状态取证，未摄取图像，也不是人工视觉或听感验收。

## 四例结果

| 样本 | 稳定候选身份 | 实际观察 | 通过边界 |
| --- | --- | --- | --- |
| 森林Crossroad跟随段 | `wwr-forest-ace469229fdc7fa9` | 181条采样，玩家横向变化约3.00、纵向约2.92；预期镜头、Follow玩家绑定保持，未死亡 | 原关短运动/镜头身份样本通过；镜头受约束未实际平移，不冒充跟随平移验证 |
| 森林Mushroom Forest跟随段 | `wwr-forest-9ce2e49aa8757c03` | 228条采样；短运动进入死亡流程，后回到原检查点坐标，记录结束时仍dying/rebirth；玩家和镜头身份保持，Switches由2到3 | 仅确认原段身份及死亡/重新选择仍复用该身份；安全短运动检查不通过，完整复生/交互恢复未覆盖 |
| 山顶Move with Cloud固定段 | `wwr-summit-395565921bbd0ba2` | 249条采样，横向约3.20、纵向约2.92；预期固定镜头保持，未死亡 | 原关短运动/镜头身份样本通过，不包括实际乘云或跨段 |
| 山顶Wall and Jump固定段 | `wwr-summit-b2effd177463261a` | 191条采样，横向约3.32、纵向约2.60；预期固定镜头保持，未死亡；最终Manager.ActiveCamera与Current一致且非混合 | 原关短运动/镜头身份样本通过，不包括墙跳挑战或相邻段穿越 |

四例各自全程玩家数量为1，玩家组件身份保持，当前SourceId/CameraKey与各例预期相同，MusicStarts均为1。每例都从独立检查点进入，因此这**不是两个山顶段之间的实际连接验证**，也没有生成它们之间的运行连接。

Mushroom Forest的第一次死亡记录在约1.078秒、玩家(72.61396,13.03899)；结束时玩家回到(69.75,15)，仍处于死亡/复生阶段。没有把“已回坐标”写成“恢复完成”。全轨迹主相机位移约0.54，但排除死亡/复生和混合后位移为0，故不把死亡震动当作同段跟随平移或另一个小关。该样本没有返回探针异常，触发死亡也没有据此被宣称为游戏缺陷；保留的是此短输入路径未达到无死亡条件的事实。

原始文件与[完整汇总](evidence/stage2-camera-rooms-r3-20261028/camera-samples-summary.json)：

- [Crossroad](evidence/stage2-camera-rooms-r3-20261028/forest-crossroad-follow.json)
- [Mushroom Forest含死亡/复生](evidence/stage2-camera-rooms-r3-20261028/forest-mushroom-follow.json)
- [Move with Cloud](evidence/stage2-camera-rooms-r3-20261028/summit-move-cloud.json)
- [Wall and Jump](evidence/stage2-camera-rooms-r3-20261028/summit-wall-jump.json)

汇总的3个`SOURCE_CAMERA_SAMPLE_PASSED`只代表上述限定检查；另一例是`SOURCE_CAMERA_IDENTITY_OBSERVED_WITH_DEATH`。四例镜头身份均有观察证据，但**独立小关、完整路线、实际相邻连接、完整死亡恢复、加载继续与组合验收均未据此通过**。

## 编译、隔离和保护

Play前通过MCP主动请求编译，compilationFinished=`2026-10-28T09:28:03.4415639Z`，状态资源确认后续域重载、非编译/更新、scriptCompilationFailed=false；运行MVID仍`38179f44-1267-480d-937e-51a24cf120c9`，编辑程序集MVID仍`b383fcae-1b05-4708-a6c7-85c5968877ff`，本轮未改业务脚本。编译完成后及四例运行后Console均读取0错误/警告，见[本轮编译回执](evidence/stage2-camera-rooms-r3-20261028/compiled-before-samples.json)及[运行后Console](evidence/stage2-camera-rooms-r3-20261028/console-after-samples.json)，不抹去前轮包诊断。

四个正式隔离根互不重复，均在`Library/PlayerFormalAcceptance/`下且有实际写入文件；根分别为`0c240ece8994409ba4e1482f4c917d09`、`92806d706cbe430e9f6079fda431edfc`、`48cdb171831c4ad0ae04074fe1fb261b`、`1a6df1fba48e4d3c94a246b2d9e4f0d2`。根内文件与SHA256见[隔离存储清单](evidence/stage2-camera-rooms-r3-20261028/isolated-store-files.json)。真实存储仍与此前空writer-lock基线一致；没有填充旧档夹具，不声称旧存档兼容或完整保存事务通过。

8346份起始受保护文件全部字节保持，包括两份A/B草稿及描述、编辑器代码、原正式三关/GUID、Scheme、包、模板和项目字体。34份包字体源与迁移后基线一致。事先保存的项目字体原字节备份未用于恢复，因为本轮没有检测到变化。见[保护结果](evidence/stage2-camera-rooms-r3-20261028/protected-after-samples.json)、[包字体比较](evidence/stage2-camera-rooms-r3-20261028/package-font-comparison.json)、[真实存储比较](evidence/stage2-camera-rooms-r3-20261028/real-store-comparison.json)。

## 最新E/W状态与接续

| 项目 | 本轮增量与剩余 |
| --- | --- |
| E05-R1 | 668根来源核对完成；补4个原关镜头样本，2个跟随段未误计死亡震动/重新选择为新段。完整边界、73危险区归属、其余段实际路线及支路/回环仍待核，R1未整体完成 |
| E05-R2 | 沿用两份内容草稿/制作描述及独立编辑保存证据；正式宿主/命中收集/组合契约缺口仍在，正式样板未通过 |
| E05-R3 / W19全覆盖 | 未实施；不把根来源对照或原关试玩计为逐小关重现 |
| E05-R4 / W20 | 新增四段动作请求、位移和失败/恢复状态依据，但等级刻度/评级、X及A→X→B仍未实施 |
| W21 | 四个原关定向样本有独立存储和单玩家证据；独立场景组合、跨边界连续动作、死亡/继续与旧进度兼容尚未通过 |

当前继续受[组合契约缺口](../design/editor/framework-camera-room-composition-gap-20261028.md)约束，不能用静默Additive成功返回冒充正式样板，不在本地复制通用加载/命中系统。后续仍须先落实正式宿主/内容契约并完成R2，再进入R3和R4；D14在评级工作真正依赖时集中确认。阶段2不签收，第三阶段不启动，历史AV继续独立保留。

最终恢复干净B02Candidate、非Play、无Trial/清理、非编译/更新，见[现场](evidence/stage2-camera-rooms-r3-20261028/final-editor.json)。没有留人工Play现场；此次四例授权已执行完，没有扩展到更多或全量测试。
