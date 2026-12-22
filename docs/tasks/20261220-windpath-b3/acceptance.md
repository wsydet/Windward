# B3 R1 独验 /root/b3_verify
2026-12-20 Windward main 8df7aa24。evidence/verify.jsonl 依序记录 MCP 代码与操作前快照，后条看结果。原生现场已有游玩痕迹。初始失焦，空车复位后角色失足，数次虚拟右移无效。GameView 已选中但 Application.isFocused=false，前台恢复未奏效。仅在 Play 临时修改非持久 InputSettings 为 IgnoreFocus 和 AllDeviceInputAlwaysGoesToGameView 使虚拟键盘生效。未写角色位置或关卡状态。
- AC5 复算 protect.csv 993 项 SHA256 差异0。沿用实施主动编译，独核 MVID 01141835-b52d-44b0-840f-c89add704d97，编译/更新/失败 false。引擎导入次数未知。
- AC1 另测右行落低道 (1.57,-2.99)，左跳两次回 (-6.41,1.02)，零重试。
- AC2 另测离车跳远漏花 (15.59,-4.08) 自动回 (-16,3.02)，车 -7。另轮右行花 dx0.39 弹至存点 17.16，走下取 Sticker 9（Status 的 sticker 仅指 13，按事件判断），goal=False，Enter 未切，左移两跳回上层 (18.39,8.01)。
- AC3 复用 WindwardCarrierMotion、Support、WindwardDandelion 和玩家风。F7 车端多挥两次反冲回车，正常右吹未见停弹事件，未证明能从车上误吹停花。误吹离车坠落自动回起点。F4 同花的停弹恢复沿用 B2 独验。
- AC4 对比前十房配置相等，核菜单、Route、顶齐和直选代码。实按 [、8，加载中 ] 被忽略。ContinueReplay 配 Enter 从 F1 到 F6，F2 蹬墙，F3 失败和手动 R 共4次，F4 补跳，F5 11.54。F6 地面吹两车复位 -7.48、5.23，存点 -8.45，登车 1，反冲再承载 4.08，车 9.02 跳离，抵达 15.52，车复位。Enter 到 F7。

F7 白线前挥旗两次掉车，延长右行后重新承载 -3.92，离车 0.06，花 dx0.55 弹至 15.68，补走至16.88，Enter 至 P1。F1–F7 全程零收集，] 从 P1 回 F7 已确认清空。
- AC6 Open(11) 后已恢复两项焦点设置，GameView、原生键盘、Application.isFocused True，Play 未暂停，起点 -15,1.02 落地，双车原位，Console 0错误。
AC1–6 短定向通过。未复测所有数字键和 P5→F1（沿用 B2 及源码），非全量或人工签收。输入采样波动，同串可有不同落点。
