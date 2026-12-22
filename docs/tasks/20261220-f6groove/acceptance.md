# R2 独验通过（候选短定向）
AC1/7 静查 JSON 仅 384 行 mantis → skiff。独立 WindpathTrialSkiff 风场差速与刚体支撑，青铜配色双实体边 0.95，挥旗护栏临时升至 2.3，无白线，提示同步。无玩家绑位或全局物理修改。实查蓝台后舟体 5 个 BoxCollider2D。外观按代码核对，未做截图验收。
AC2/3 实走 evidence/verify.txt 为关键 Trace 摘录。键值首位十六进制、其后十进制帧数。P=06 810 0150 144 510 120 030 06 12 515 129 040 。
- first P 810 0120 右侧右挥，实载 6 开金台。续 dock 06 810 045 24 810 042 14 810 0120 靠岸左侧右挥再左挥，反行右侧再右挥。续 finish 06 124 515 120 030 主动跳出通关。
- empty 06 810 0150 144 510 120 030 810 0190 空吹至 9.06 未开金台。center P 把129换122 再 24 810 045 14 810 0100 中间左挥、右侧右挥。
- jump P 118 510 15 a8 152 050 跳挥越过落点坠落，重试蓝台。续 more 06 110 515 119 040 810 045 24 810 0120 中间右挥、左边行进中左挥。续 right 06 24 810 090 右侧左挥。各站立挥旗均有反冲及相对位移，落回舟内。未穷举输入帧。
AC4 993 SHA256 全一致。F6 首车宽3原无白线，单碰撞体，实吹开蓝台。F7 seven 06 110 515 129 030 810 085 平车单碰撞体且白线在，载人至0.06，未续走全关。
AC5 实施主动编译记录核对，本轮未改代码，独验加载 MVID 24135e62-3156-4951-967a-f05300d84dde compiling/updating/failed 均 false，前后 Console error 0。
AC6 Open(11) 后确认 device 空，末两布尔为 Play 和 pause。首车在，风舟未激活。
11 ready=True pos=(-15.00, 1.02) grounded=True goal=False retries=0 saved=False sticker=False native=True Keyboard:/Keyboard  (UnityEditor.GameView) True False first=1 white=False skiff=0
