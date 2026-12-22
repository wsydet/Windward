# 风径 6C · AC2 制作计划
使用 WindwardRoomProduction 从 PrologueA 和 Adjacent_Ready_Level 逐房创建主题为序章的两份单屏内容。保留旧图、关卡与候选文件。新图和独立入口 ID 均为 windpath.pilot.v1，路径及验收边界见任务 03b。Graph.asset 以 AuthoredWorld 布局，中心 (21,12) 和 (63,12)。独立默认与过门出生加 0.91，含半身高 0.875 和 0.035 落地余量。成对端口 Right/1 ↔ Left/1，P2 After 右口留空不接，止步墙设在 x39–40。P1 溪底按候选 TrialCreek 从 8 降至 6。P2 平地 x12–14 低位触发并换旗，x25–38 单向台高 11.6。
先核门禁与菜单，再在工具根创建计划与图、验证、生成白盒、附加地形、生成预设及独立入口。仅用 Unity 编辑器隔离根做 P1 禁旗、双向过门、P2 授旗前后与重入、复活、冷重启验证。无构建。

## 2026-12-21 实施自检

[独立图](../../../../Assets/Game/Development/Windward/LevelAuthoring/Windpath/Prologue/Graph.asset)和 [Level](../../../../Assets/GameResource/Resources/Config/WindwardFlow/WindpathPilot.asset) 使用 windpath.pilot.v1。编辑器单开 FrameworkScene，Windward / Windpath / P1 New 开独立新档，停止 Play 后 Continue 读本次最近试点。没有中途检查点或贴纸。保留原宿主 PrologueHost，图仅两节点。每房 DefaultTrials 有 Single 和 Adjacent 的 Ready、Spent，P2/After 是授旗后诊断。Pilot 目录保存正式独立 Trial 和 Config。

|房间及制作回执|Scene GUID|出生与端口|
|---|---|---|
|[P1 溪阶](../../../implementation/room-production/wwr-authored-fc2f4302b60748a0ae847f30c83b23a9/)|3d0c66de27743c4459c8e355b7e84829|(7,7.91)，Right/1 到达 (40,9.91)|
|[P2 旗坡](../../../implementation/room-production/wwr-authored-5b194475af9247babda3fb58d03688ba/)|b3c2f4f06fbff4c4582c037bc3012c8a|(51,7.91)，Left/1 到达 (44,9.91)，Right/1 仅出未接|

P1 和 P2 Before 使用 Base 空集，After 和 grants 使用 Wave，仅 windward/flag-wave。事件 windpath.p2.flag 由 FlagRelay 触发，挂旗和完成标记按提交结果切换。单屏镜头沿用 PrologueA，中心落在 (21,12.1875) 和 (63,12.1875)。P1 局部 x35–38 抬高 1，P2 局部 x3–8 降低 2。P2 最右止步墙 x39–40，门洞预留。视觉采用序章背景、深色白盒边、薄荷色落脚线与金色单向台。未做完成版装饰或人工画面签收。

- 正式工具门禁放行。四个能力状态可达，两房默认点和到达点均有支撑，三口预留区无占用。图、场景、预设与入口经 Unity MCP 创建并普通刷新。没有改动 C#，沿用 AC1 已加载程序集。Console 读取无错误，另有菜单归属警告。
- 键盘回放 D 右行、Space 短跳上阶、长跳过溪。P1 和 P2 授旗前按 J 未发旗。全局 x53.82 触发，成功保存从 1 次增至 2 次。A + J 反冲成功。回 P1 时事件保留、禁旗，再进 P2 仅开放挥旗，累计过门 3 次、授旗 1 次。高岸起跳后左挥再右行，落点 (73.49,12.49)。
- 通过 RequestEnvironmentalDeath 请求一次死亡，复活在 P1 且事件保留。退出 Play 并 Continue，同一 runId 恢复 P1，仍禁旗，实走进 P2 恢复挥旗且新增授旗 0 次。
- 后续新档清空事件。跳过触发区，一路到 x80.48 止步，仍无旗。回走到 x56.00 提交一次，站定后未重复授权。早先独立按键探针无位移，以上结果取后续完整实走。
- 验证限编辑器和隔离档。默认预设只核配置捕获，未逐个启动诊断模式。未构建 Player、未验收美术或全路线。回退可停止 Play，仍从原菜单进入旧路线，未替换原入口。原始记录归任务 20261221-windpath-6c 的 b-route、b-landing、b-redo、b-skip 四份 CSV 和对应状态 JSON。
