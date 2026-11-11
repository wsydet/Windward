> **文档角色校正 · 2026-11-11**：历史误开图诊断。原RoomCoverage等旧候选已清理；这页保留识别错误Graph的教训，不再作为当前窗口选图指令。 [对应后续记录](../../../implementation/current-state.md)；[当前状态](../../../implementation/current-state.md)。下方旧日期的“最新/未执行/通过”保留原发生时点。

> **2026-11-10 权威入口补充：** [地图版本关系与完整Graph清单](map-inventory-20261110/README.md)。本页保留“误开RoomCoverage旧图”的诊断价值；当前森林18房20边，Flying/Travel暂缓、Jump由用户自测。下方旧Play/旧覆盖率/早期失败均为历史，继续前读取最新剩余验证清单与MCP真实状态。

# 连接图窗口误开历史样板（2026-11-03）

用户截图的窗口实际Graph为Assets/Game/Development/Windward/LevelAuthoring/RoomCoverage20261028/Prologue_Graph.asset（GUID f300571edd69dc84f9157b86ff2de0c6），其A/B仍Right/1↔Left/1窄口，C/D为Right/1↔Left/2，旧尺寸40×22及旧图坐标，造成与本轮采用关卡不符。该窗口图为clean，未覆盖用户未保存图。

已通过现有WindwardRoomGraphWindow.SelectGraph切换到ConnectionClosure20261031/Prologue/Prologue_Graph.asset并FitRooms，不更改任何历史资产、当前连接、图坐标或Scene。当前三条边逐一核对真实世界Anchor差值均(0,0)：A唯一连续宽口web-prologue-a-right-0-2↔B web-prologue-b-left-0-2；B Right/0↔C Left/1；C Right/1↔D Left/1，均双向。窗口状态栏明确当前候选路径，D→森林仍独立单向章节转场，待联调。

接续重新打开窗口时优先核对完整Graph路径，不能仅凭相同PrologueA/B/C/D名称或RoomId判断采用的是哪套资产。历史RoomCoverage只作对照，不继续对其修地形或改连接。本轮无C#/asmdef修改、无运行测试、无主仓库提交推送。
