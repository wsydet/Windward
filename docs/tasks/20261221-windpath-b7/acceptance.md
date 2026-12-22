# B7 R1 独验通过
Windward Play，独验仅写记录。evidence/verify-*.txt 首行按 implementation.md 键码展开传 Replay，部分轨迹每两步取样，保留事件。13 条定向 Input System 回放均零重试到岸。未做全量、全方向或实体手感验收。

- AC1 通过。ring/light 双耗取环一次后可再冲，100步同 x4.94 高4.37/4.97，112步下降速度2.5/约0.9。单耗查实施 single 与补满逻辑。
- AC2 通过。chain 第60/66/78/112/120步滑翔、水平冲、再展、挥旗、再展，末段两项为零。斜冲见 p2b。
- AC3 通过。wall0/wall 同墙两蹬，接触未补，首次蹬后零/双满，第二次仍零/双满。spring/spring2 红菇一/两次，boat/boat2 登舟后连续承载5步一次/跳回二次，保留档零也可过岸，恢复档双满封顶。重复事件可触发补给，刷取风险据重复计数与 Contact 代码判断，未在两次间再次耗尽。站稳持续不重复补。风舟过岸样本从舟上跑跳滑翔，未检验全程驱舟。
- AC4 通过。查 Layout 只读原 JSON 台面与环。p2/f8 原解一挥/两挥续旗，p2b/f8b 零挥，F8 未取环。
- AC5 通过。查编辑器限定、技能开关、中文提示及数字键循环。verify-nav 每行记录按键前状态。Enter 从19循环13，5到17，G切开、R保持，1回13默认，切房未见状态残留。加载未 ready 时按键会忽略。复核实施主动编译记录与当前加载 MVID bc42e076-c504-4d4d-8d10-f7c683b1fc81，非编译/更新，Console error 0。protect.csv 重算1009项差异0。
- AC6 通过。Open(13) 后 GameView 聚焦、Play 未暂停、回放设备空、Keyboard、默认关、起点落地，见 verify-nav 末行。

## AC3 补验 E17 风舟重复驱动
verify-drive / verify-drive2 首行完整输入，轨迹保留事件及第81步起逐步状态。两串均以驱舟为目标，未要求到岸。
实测恢复档可反复刷旗，且早于反冲落舟。drive 第100步站稳双补，112步向右挥旗耗尽，脚仍着地但承载瞬断，113步重新承载，117步满5步已补回旗，此时仍在挥旗，120步才产生第2道风并反冲。实际落舟后第148步再次站稳已是满旗。drive2 连续两次右挥，站稳 ×2、×4 均旗0→1，×3、×5 落舟均旗1→1，风舟推进至 x=6.57。B7-RISK-01（AC3，机制风险）若正式采用仅真实落舟才补，应排除挥旗起手的瞬断。实验按支撑连续计数复现此风险，未修改。
恢复 13 G=False ready=True pos=(-16.00, 3.03) grounded=False goal=False retries=0 GameView True False True Keyboard，Console {"success":true,"message":"Retrieved 0 log entries.","data":[]}
起点落稳复核 13 G=False ready=True pos=(-16.00, 3.02) grounded=True goal=False retries=0 GameView
