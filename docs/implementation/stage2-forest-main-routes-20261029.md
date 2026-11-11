# 两新森林小关完整主路线（2026-10-29）

本轮三条明确授权的完整主路线均在限定范围通过。最终[汇总与全部尝试索引](evidence/stage2-forest-main-routes-20261029/summary.json)选取3份通过且清理正常的回执，共1292条采样；每条内部保持同一玩家和run、BGM启动一次、健康100、死亡/恢复0、最多1玩家，镜头归属偏差0。不是原整关样本，也不替代其他森林/山顶或阶段2整体验收。

用户[明确授权及边界](evidence/stage2-forest-main-routes-20261029/authorization.json)为这两份独立内容及现有邻接、三条完整路线。只使用Ready到达预设（已实现挥旗已解锁且初始有余量）；没有把关卡所需能力和测试已解锁能力合并，也未据动作次数或用时评级。

## 实际路线与结果

| 用例 | 实际连续路线与终点 | 用时 / 采样 | 回执 |
| --- | --- | --- | --- |
| S-MainSingle | 正式下口(77.5,45.66)→原左竖井→原上检查点→原塌陷口→原螳螂登乘/实际风驱/低处再次登乘→出口跳跃与原阶梯→右口站稳(89.241,58.640) | 16.58秒 / 526 | [单关](evidence/stage2-forest-main-routes-20261029/editor-6de6b449ad8e4906b0980eaab86d8bdf/S-MainSingle.json) |
| S-MainAdjacent | 相同正式下口与完整Stand前段→实际跨右接口进入Bounce→原左检查点触发区激活并站稳(93.449,58.640) | 17.08秒 / 542 | [邻接](evidence/stage2-forest-main-routes-20261029/editor-9c19984a27d74d42b9108747524d5a90/S-MainAdjacent.json) |
| O-MainSingle | 正式左口→原334394813及449786399方向蘑菇→原578296993中央塌陷平台→原左上平台站稳(101.837,69.640) | 8.67秒 / 224 | [单关](evidence/stage2-forest-main-routes-20261029/editor-c52254c634614516ad1eb746501dfdcd/O-MainSingle.json) |

Stand原地形先通向上检查点；最终输入按这个实际顺序接续螳螂，不额外绕回检查点消耗载具离台次数。螳螂的原尺寸、风合成、搭乘/自然回位规则和实体保持；观察到真实承载和风驱后移动超过原起点，出关时的自然回位不是玩家死亡或会话重启。两条Stand各记录4次挥旗、2次已有地面旗跳。Bounce记录两只原蘑菇的真实Launched事件、中央平台Counting事件及5次已有挥旗；首段一次安全回落后仍在同一连续会话重新尝试，没有死亡、复生或中途重开。

邻接项实际Crossings=1、LoadCount=4、UnloadCount=2，终点只保留Stand/Bounce两份内容；原Bounce检查点身份已激活。终点是其真实触发区内的站稳位置，不是把玩家移到预检代表点。单关各只加载本关内容，未把相邻内容偷偷当作独立单关的支撑。

稳定身份保持：

- Stand：wwr-forest-7553d1e6c32e272b。
- Bounce：wwr-forest-2df1548254742f3d。
- Stand检查点：forest/1820702166/6271823670815076622/checkpoint-9025530827235013759。
- Bounce检查点：forest/828152402/6271823670815076622/checkpoint-9025530827235013759。

## 输入、编译与证据边界

正式WindwardLevel / EmberLevelTrialSession入口启动，每轮冻结新的隔离开发库。观察器只通过虚拟键盘输入和已有游戏规则前进，未设置运行玩家位置、速度、健康、能力或跳过Fsm接线。输入推进置于Unity游戏Update循环，按游戏时间计持键，避免编辑器回调时序影响短按；保留90秒外部上限。正式支撑所有者用于判断登乘，实际载具事件另作记录。

本轮C#各批主动经MCP请求编译，加载新程序集后读Console再Play。最终Editor MVID为0fbeea4f-2c50-44ad-8d81-cb6e7b136459；[最终编辑器状态](evidence/stage2-forest-startup-20261029/final-editor-state.json)确认非Play/Trial/清理/编译/更新、scriptCompilationFailed=false、timeScale1、无测试键盘、无运行玩家，恢复干净B02Candidate。[最终Console](evidence/stage2-forest-startup-20261029/final-console.json)错误/警告0。Bounce通过后仅调整Stand输入及未参与该单关的载具实验；该单关全程无载具实例，既有通过回执沿用。

28份未通过的主路线尝试保持在各自editor-*目录：包含入口等待超时、接近点/碰顶/短按/持键错误、原危险区真实死亡以及安全地面未完成的输入。安全回落、局部机关经过和抵达最后台阶均没有提前记通过；一次最后台阶补按请求在试玩已停止后被拒绝，没有注入输入。

载具受风诊断曾把约0.015的竖直间隔当成缺陷。默认物理场景对照显示原查询本身已接受该接触，0.075远间隔仍不受风；首次预览物理场景夹具不适用于该默认场景查询。临时受风范围扩展已从本轮字节备份完整撤销，[恢复凭据](evidence/stage2-forest-main-routes-20261029/wind-query-experiment-restored.json)与[原逻辑复验](evidence/stage2-forest-main-routes-20261029/carrier-contact-skin-original-restored.json)保留。最终Stand使用原WindwardCarrierMotion，未把错误假设写成公共API缺陷。

## 产品接线、构建及保护

本轮留下的运行/适配修正只有正式进入Loading暂停凭证、取消时先排空已接受进入事务、原塌陷平台无占位初次启用准备，详见[启动时序与独立Player回归](stage2-forest-startup-20261029.md)。Windows R2构建及Player验证覆盖启动/保存继续/安全跳离/菜单清理和退出，不是这三条完整主路线的Player验收；后续改动仅为Editor输入观察器，未修改构建内的原载具逻辑。

沿用ForestCanopy20261029六节点候选、已规范化接口和认可Scheme。本轮不改地图、端口、检查点位置、原正式三关、候选GUID/房间身份或旧回执；不重跑WindwardFormalAssembly，不升级包/模板，不提交或发布。[14540份基线最终保护核对](evidence/stage2-forest-startup-20261029/protection-final.json)另核对34份包字体源和真实存储。旧27项/1900采样及旧Windows/Player结论保持原范围。

## 实际E/W状态与未覆盖

| 项目 | 本轮实际状态 |
| --- | --- |
| E05-R1 | 小关数据/十二槽/图/到达预设及既有候选继续有效，仍部分完成 |
| E05-R2 | A/B限定正式单关/相邻样板结论保持；本轮不代替其他组合签收 |
| E05-R3 | 森林两新关完整单关及Stand→Bounce完整邻接新增通过，原三关逐小关全覆盖仍未完成 |
| E05-R4 | 未评级、未制作X；挑战依据来自实际事件，不按名称/顺序/Tile数自动评级 |
| W19—W21 | 已有产品实现及限定通过证据保留，整体仍未签收 |

未覆盖：其余森林/山顶及可选分支、全体危险区逐条死亡、具体难度刻度与评级、X及A→X→B、这三条完整主路线的独立Player运行。阶段2不整体签收，阶段3不启动。
