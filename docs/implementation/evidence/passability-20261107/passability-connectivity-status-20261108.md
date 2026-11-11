> 最新状态：预览生命周期修复已编译并通过针对性回归；Unity现为Edit，无活动Play。网页用户确认已恢复显示。详见 [修复及验收进度](terrain-preview-fix-and-status-20261108.md)。下方为历史记录。

> 最新补充：运行地形视觉发现缺陷。Top、NearTop、VeryClose 有大量空 Sprite，物理主线通过不等于设计视觉通过；详见 [排查记录](terrain-visual-runtime-audit-20261108.md)。尚未修复。

# 2026-11-08 可通关性与联通性进度快照

当前结论：山顶隔离 FW 候选主线已打通，但全项目可通关性与联通性尚未完成验收。不得将本次候选主线通过表述为所有关卡、全部分支、双向接口或正式整章流程通过。

## 已确认范围

- 山顶隔离 FW 候选：10 房主线及 9 条前向连接已按真实能力和 forest.unlock.wall-tech.v1 事件门禁实际试玩通过。Top 原出口触发区内稳定接地，健康 100。
- FollowCloud 及后五房本轮已补齐；失败尝试、自然死亡恢复和复测证据均保留，详见 summit-fw-candidate-results.json。
- 10 个原 Room 与来源 Scene 指纹保持；原 Legacy、正式路线和既有连线保留。候选未替换正式路线。
- 森林已有主线路段、能力解锁与部分贴纸收集保存证据；具体范围以逐关结果和 progress.md 为准，不能扩大为森林全分支通过。

## 未验与后续收口项

- FlyingMantis Top/3 → LonelySticker Bottom/1：尚未通过；此前载具启动、登乘与停靠等局部证据不能替代完整接口通过。
- FollowCloud 柱下直接重新乘云等辅助路线、未覆盖的贴纸分支以及必要反向接口：仍需按逐项证据补验。
- 山顶原 Legacy 与正式路线：隔离 FW 通过不能直接计作原版本通过；尚未完成正式路线采用与端到端验证。
- 正式章节结束、章际推进和保存续玩：尚未形成覆盖全流程的验收结论。Top 候选未绑定正式路线，canonicalEndingAccepted=0；仅物理出口到达通过。
- 蓝图静态连通与实际角色通行分别记账；未实测方向不得仅凭连线存在标记通过。
- 本轮没有新增妙搭发布；线上版本不能据此宣称已包含全部后续修复或隔离候选。

## 最后已核验的暂停与保存状态

来源为 summit-final-pause-and-save-verified.json 与 earned-after-summit-main-route-validation-15.json；本次仅记录文档，未重新操作 Unity 或重新核验实时状态。

- Play 15，同一 RunId：e0eb80d3608d45d69eb8e62eebe3c535。
- Level：windward-passability-summit-fw-candidate-20261108；Top，位置 (385.7854, 93.6399841)，暂停、接地、速度零、健康 100。
- 最新保存回读累计死亡 61；六枚贴纸 4、5、8、11、1、12 各一；真实 FW 能力与事件保留。
- 未重复启动或导入旧档。Top 曾使用本轮新保存的当前检查点，经正式 Save→Return→Continue 在同一 Play/Run 内重试。
- 最新保存 SHA256：c84fa517117ca86ead7499cfc768dd18bbc8d4c48df6a077988f4812f871a41e。

## 接续依据

- [逐关结果](summit-fw-candidate-results.json)
- [山顶主线汇总](summit-main-route-validation-summary.md)
- [最终暂停核验](summit-final-pause-and-save-verified.json)
- [持续验证记录](progress.md)

下一次继续应先读取当前 Unity Play/暂停状态并与上述记录对照，不重复启动、不盲目恢复归档；按未验清单补证，所有必要范围收口后再宣布全项目验收完成。
