# 01 AC2 运行实施
2026-12-21 Windward@b79fd5655be1b8df，main 8df7aa24，guard null，起始已在编辑态。原始五份改动前代码保留 backup01。WindpathSummit.cs + 新 partial WindpathSummit.Ridge.cs / meta，WindpathGlider.cs 后处理下沉风，WindwardFlagActor.cs 会话补旗，WindpathPilot.cs 与 WindwardFlowModule.cs 新增 FreshS4 及事件种入，隔离档路径复用。绑定见 interface.md。
S4 五步仅正右真实消耗及顺序补翼进度，单缺旗也会消耗环。S5 两菇按真实弹射事件分阶段开台，S6 双蓝台和 S5 中台需两步实际支撑。S6 复用 C4 风区与实体岸，不设虚线门。辅助仅键盘无方向且水平箭头 5 格内向右，主动方向不覆盖。底栏沿用 S2 抑制，回程和落金台开返路。
首次 MCP 普通 Refresh + RequestScriptCompilation，程序集 01cac824 → 6bff2b70，首次查询空，30s 后恢复，idle，Console 0 error，存在菜单归属告警，导入次数未知。复核脚底高度后再发 scripts compile=request。
二次 MVID 726a792c-d063-4a98-b947-b7e9b3229fb2，Chain / FreshS4 反射 true，compile/update/play 均 false。编译自检，未跑测试或 Play，实走待 02 绑定和 03 独验。
二次重载后 Console 0 error。
## V01 AC2 2026-12-21
纠正上文的 5 格内辅助，删除 NearInstruction，无方向保留 ctx.Dash.Direction，显式方向保持，只有 S1 第二段键盘明确正右可辅助。核对 UPM db3ef35efd71 1.0.0 的 Awake 静态 instance 及 OnEnable/OnDisable 动作订阅与移除所有监听。检测器随唯一玩家 WindpathGlider 启停，所有山顶房间共享，不随预载房各建。未识别设备时提示默认键盘，手柄事件切换，S1 按下沿优先取实际起手设备。改动前备份 backupV01，制作 guard null。重编前 MVID 0f56d18e-97ce-4dfd-baf2-cf692587cad8，主动 scripts compile=request。未进 Play，设备切换实测待独验。
重载后 MVID 6f6bf2a4-92ef-4003-ae49-0fd4fbfc6cdb，反射确认 NearInstruction 已移除且 Devices 已加载，compile/update/play 均 false，Console 0 error。
