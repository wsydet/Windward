# F6 风舟 R2 实施

限定候选 WindpathTrial，JSON 仅 F6 第二车 skiff。独立 WindpathTrialSkiff 使用通用平移支撑与风场，甲板左右风力差驱动。双侧 0.9 宽、0.95 高固定挡边，乘客挥旗时升起细护栏至 2.30，末次站稳挥旗帧后保持 0.55 秒覆盖反冲。未写玩家坐标、速度或修改原螳螂和全局物理。993 个保护 SHA256 一致。

Windward@b79fd5655be1b8df 旧 F6 已通关退出。MCP 普通 AssetDatabase.Refresh() + CompilationPipeline.RequestScriptCompilation()，导入次数未知。678ce970-0c71-4ed7-abb6-e198222c23a1 → e1240e93-eae8-442f-b339-732df559896b，空闲无失败，Console 0 错 19 警告。首次无护栏试走 x1.81 挥旗 vx -15 vy 14，脚底 5.21 → 7.09 越过挡边，跌落回存点。退出后加护栏再请求编译，状态查询空返回按规范等待 30 秒。

第 1 次重连恢复，MVID 24135e62-3156-4951-967a-f05300d84dde，编译、更新、失败全 false，Console 0 错 20 警告，无 WindpathTrial 条目。Ferry() 进候选，ready 后 Replay(11,keys)，各串间等待完成，ContinueReplay(keys)。按十六进制首位键值和十进制次数展开，1 右 2 左 4 跳 8 旗。evidence/impl.txt 为全轨迹。
- 06 810 0150 144 510 120 030 到蓝台 x-4.19，点亮存点。
- 06 12 515 129 040 06 810 0100 到风舟 x1.62 右吹，舟 x1.14 脱离，舟 x2.84 重新支撑，金灯 x9.00 实载净位移 6.24，玩家 x7.18。
- 06 124 515 120 030 从舟内越挡边到金台 x17.32，goal True，零重试。输入步进随帧采样存在偏差，需按落点调整。
仅本轮通路短自检，反向、边缘、行进、靠岸、负例与最终原生聚焦交独验。保留 F6 通关 Play。
