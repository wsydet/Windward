# C5 R1 独验 · 2026-12-21 15:49 +08

Windward@b79fd5655be1b8df Unity 6000.5.4f1 定向通过，手感与人工签收待试玩。独验未改代码，核对实施最后一轮 MCP 主动请求后的实际加载 MVID a36c6e35-133e-43dd-b3b3-14e4f912f1fe，Play 与退出后编辑态均编译、更新、编译失败 False，Console error 0，有既存 Windward 菜单警告。引擎实际导入次数未知。protect.csv 1003 条 SHA256 全部匹配。

证据 evidence/verify.txt 为实跑状态、关键事件和部分轨迹，重复的早期事件来自同房累计 Trace。编码见 implementation，0 表示续跑，native=True 在回放记录中仅表示设备已解除。R、Enter、F 键用 Input System 对当前键盘排入按下释放，未人工按键。无瞬移过关。

- AC1 通过。upper 实跑 S6 上线，Enter 后 door 是 S7。hold、low、alt 各失败一次回蓝台，cross 一收一展到 (37.17,8.01)。核对 CrestLift 与身体判刺。旧序、互斥、能力与收集入口按源码核查，序章后 F1、F7 实测 21 房辅助变 False。未穷举绕课或重跑旧章。
- AC2 通过。cross 后 Enter 到峰井，r0 至 r4 是各层 R 后读数。jet 吹轮到井底，kick 斜冲穿环实补翼、再冲真蹬至中台，spike 触刺回中台，rise 控高到肩。spring 转晚回肩，R 后 spring2 真弹登顶。顶台 R 再两跳 up 到 S9，locked 初按 S 无效，return 离区，back 左行回木台再按 S 返回顶台，idle 不弹，up2 可重上。反馈采用现有图标和动态提示，未做完整连线扫光。相机按代码核查。
- AC3 通过。walk 步行到 S9 金台，Enter 再 R 得 start10。flag 空袋触旗，again 反复经过到出口只一条结算，F11 reentry 保留快照。另用反射准备 11 枚模拟背包和未结算状态，full、exit 触旗，over 真上冲越旗，x24.07 时 y13.08，至 x39.07 才结算。实际 SummitHint 返回 11 枚及 13 / 10 / 5 / 12 / 9 / 4 / 6 / 7 / 8 / 1 / 11 与 Enter 返回序章，按 Enter 至 6。只核对显示字符串与 GUI 调用，未核屏幕裁切、全程实收或跨会话持久化。
- AC4 通过。停旧 Play 后编辑态复核，再调用 Crest 一次。final 为启动中，ready 为就绪读数，S7 (9,5.01)，空袋零失败，无回放，原生键盘，GameView 焦点，正常速度，Console error 0。未再修改资源。
