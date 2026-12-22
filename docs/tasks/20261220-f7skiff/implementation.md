# F7 风舟 R1 实施

仅改候选 JSON F7 与 Layout 的 F7 花心宽度，判定与白色区域同宽 3.8。复用原风舟，甲板高 3.5、舟程 6，花心 (7.8,2)。从舟内靠右接近挡边时右跳并按住右。未增加终点锁。其余 11 房 JSON 逐字不变，protect.csv SHA256 比对 993/993。

Windward@b79fd5655be1b8df 旧现场为 Windpath Trial P1，退出后普通 AssetDatabase.Refresh() + RequestScriptCompilation()，引擎导入次数未知。重载断连 30 秒第 1 次恢复，MVID 24135e62-3156-4951-967a-f05300d84dde → 0f486923-5eda-4943-8d44-27cf40eeadcd，编译、更新、失败均 false。Begin(12) 后 Play 切换断连 30 秒首次恢复。编译后和 Play 自检 Console 均 0 错 19 警，无 WindpathTrial。

Replay(12,keys) 首位键掩码加十进制重复数，0 空 1 右 5 右跳 8 挥旗，输入采样略有波动。evidence/route.txt 和 unpowered.txt 每 10 步抽样。
- 06 110 510 131 025 810 0100 122 515 172 020 上舟 x-8.92，挥旗反冲后舟 x-5.39 重新承载，舟 x-1.38 离舟，Flower launch 7.8 dx=-0.93，Checkpoint 15.84，Arrived 16.04，停 x17.50，零重试未取 9。
- 06 110 510 155 515 160 030 未挥直接右跳，舟 x-7.50，跌落重试 1，回 -16,3.02。
- 首串尾改 124 515 168 020，dx=-1.70 上岸存点 x15.08，停 15.94 距金台略差，保留此候选 Play 交独验。first.txt 和 late.txt 为中途抽样。
仅短定向自检，取返、切房、离台撤销和最终原生键盘聚焦交独验。未测所有反冲或边缘绕解。
