# S6 结尾人工验收（2026-10-24）

本次只准备人工条件，不重跑已通过自动专项，不代替用户签收。沿用 [结尾实施记录](S6-ending-20261024.md) 的正式完成事务与 EUI，生产代码和 Prefab 未改。本次改动仅 Editor/UNITY_EDITOR 人工工具。

入口：`WindwardS6ManualWindow.LaunchEnding()`，操作窗 `Windward > Acceptance > S6 Keyboard Manual`。复用既有 Boot 和正式山顶资产，从已通过报告 `s6-ending-20261024-141945-9658eb.json` 的隔离存档复制到新目录，原存档及所有证据不修改。副本通过公开保存 API 准备未完成轮次，保留上次完成旗面，当前旗面与其不同；受控成绩起点 01:02:03、死亡 7，不代表完整路线游玩成绩。进入山顶后正常遵守区域计时规则，接受完成时冻结。

人工步骤：
1. S6 人工验收窗口点击“制造保存失败”，再点“触发山顶完成事务”。工具调用正式显式出口路由，不自动操作结尾按钮。
2. 点击 Game，检查成绩、左侧上次/右侧本次旗面、保存失败提示；等几秒确认成绩不再变化。点“取消”，应恢复山顶控制。
3. 回人工窗口再次“触发山顶完成事务”；点击“恢复保存”，再回 Game 点“重试”。应提示已保存，保留本次冻结成绩和两面旗。
4. 点“返回菜单”，再点正式菜单“继续”。应恢复相同结尾成绩和旗面，不进入新的游玩轮次。

文件占用仅针对本次 Library/WindwardS4 隔离存档的 index.json；窗口关闭或退出 Play 会释放占用。请勿重新点击 Launch，当前会话留给人工。结果尚待用户确认。正常退出应用保存链、手柄、S7/S8 不在本次验收范围。

编译及现场状态待本轮实际确认后追加。

首次人工工具编译已加载新入口，无错误；发现 CS0618（FindFirstObjectByType），按 Unity 提示改为 FindAnyObjectByType 后再次主动请求编译，首次警告记录保留。首次编译恢复第 4 次确认；未启动自动验收。

## 本轮实际交付

2026-10-24 15:07:54 人工现场 READY。MCP 确认 Play=true、ManualBusy=false、level=summit、Active 存在、Playing，成绩 3723 秒/死亡 7（山顶安全入口停表）。原入口仅启动一次，无自动用例执行。记录沿用 Boot 命名：[人工 TSV](evidence/s4-keyboard-manual-20261024-150202-c546bf.tsv)，实际属于 S6 结尾。

弃用调用修正后主动编译，第 6 次恢复确认非编译/非更新，runtime MVID=f6b4e701-cad7-4e9e-8dcf-fb326e4a35bc、Editor MVID=0a8ee9cb-3917-475c-893f-eae80047a78e，LaunchEnding 可见，无编译错误或警告，保留两条 MCP 重连警告。进入 Play 后第 5 次查询恢复，先确认原会话初始化中，再确认 READY。保留 Play，交付后不修改代码或资源；人工结果待用户反馈。

## 用户授权代理交互验收（2026-10-24）

用户请求“你帮我验收一下”。开始核对实际已退出 Play / FrameworkScene，旧人工记录只有保存占用及释放，无完成事务。旧 Console 含 GameLauncher.OnBootUpdate:147、WindwardFlagEditor.Update:83 空引用及 WindwardMushroomPresentation.OnDisable/Down Animator 错误；已原样保存 [旧异常证据](evidence/s6-ending-pre-agent-console-20261024.json)，触发原因尚未定位，不称为已修复。

没有代码/资源修改；核对已加载上轮确认的 runtime/Editor MVID 及非编译/非更新后，只重新启动一次已有 LaunchEnding。新隔离目录 ending-view-20261024-151915，记录 [TSV](evidence/s4-keyboard-manual-20261024-151916-18b17e.tsv)。Play 后第 4 次查询恢复，等待原会话 READY 后操作。

代理通过现有人工工具制造真实文件占用，调用正式 summit→ending 路由；通过现有 UI Button 的 pointerClick 事件操作取消、重试保存、返回菜单和正式菜单继续。未运行旧自动专项。结果 [代理验收证据](evidence/s6-ending-agent-review-20261024.json)：
- 失败时未提交完成，Finished，01:02:03/死亡7保持冻结；[失败截图](evidence/s6-ending-agent-failure-20261024.png)显示前后不同旗面、清晰错误提示及两个按钮。
- 取消恢复 Playing、玩家存在、TimeScale=1、CanActivateCheckpoint=true。
- 第二次失败后释放文件占用，页面重试成功；[成功截图](evidence/s6-ending-agent-success-20261024.png)提示已保存，单一返回按钮居中。
- 正式菜单继续恢复同一完整 JSON 快照、3723秒/死亡7，两面旗保持一致；SuccessfulSaves仍为2，没有重复写入，Active=null，Finished。
- [续玩截图](evidence/s6-ending-agent-continue-20261024.png)已人工读取检查（代理视觉检查），当前 Console error/warning=0。

本次范围通过，但操作使用 UI 事件而非物理鼠标/键盘，不替代用户主观审美/听感签收，也未测试重启应用。旧异常仍须单独定位，不被本次通过覆盖。最终保留 Play 于续玩结尾页，保存占用已释放。S6 正常退出应用保存、S7/S8未完成。

旧异常后续定位及本地修复见 [生命周期诊断](S6-lifecycle-diagnostics-20261024.md)：旗面输入和蘑菇清理增量验证通过，框架 Play 重载后 Fsm 丢失已复现待框架修复。现场经授权释放。
