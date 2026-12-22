# AC3 R2 未通过
Windward@b79fd5655be1b8df 重连第2次成功。启动前编辑器布局 FallbackEditorWindow 错误一条，实走未新增 Console 错误。protect.csv 1055 SHA256 一致。
V01 阻断。从 Fresh e69e45b0b1114d13bf7694de38ba30d1 真实键盘模拟过 P1、P2，授旗一次、挥旗一次、过门两次。P3 x99.52 起跳落桥下，沿三阶回到 y13.89 后 x99.19 再跳仍落下，va.csv、vb.csv 风速全零。三个场均存活，碰撞和场启用，玩家 WindwardWindReceiver.enabled=true 但私有 _context 空。建议检查 P1 禁旗后 P2 解锁和跨房时接收器重绑。未覆盖 P4、P5、死亡、读档、去重、返程、人工试玩和构建。输入已清理，退出 Play 交回。

## R3 V01 已修复，AC3 定向通过
Windward@b79fd5655be1b8df，复用 fix.md 编译记录。全新隔离档 RunId 348aae5d3ea3430caaffc76f77fb322c。键盘回放 vc.csv P1→P2 授旗一次、挥旗上岸，P3 挥旗数保持1、+8顺风153样本，过桥到 P4 逆风 -8。蓝台第三次保存后以 RequestEnvironmentalDeath 请求环境死亡，vdeath.json 恢复 (147,8.89)，能力保留。vd.csv 见 +5、−3 的抵消与 P5 回湾 +8，四次过门。vupper.json 上层背包空，ve.csv、vlower.json 下层拾取13提交1次。
退出 Play 再 Resume，vresume2.json 同局恢复(187.60,8.91)、挥旗与唯一13。vf.csv 逆向 P5→P4 再回 P5，vdup2.json 再经下层(195.43,6.39) 仍仅一件，提交0。保护清单1055哈希一致，Console 0错误。输入清理并退出Play。未逐门倒走其余三口，未测试自然陷阱致死、构建或人工手感。新档P3试玩交收尾。
