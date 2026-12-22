# Windward 20261221-windpath-c1 R1 独验通过
/root/c1_verify，Windward@b79fd5655be1b8df，短定向 Play。核实施主动编译，实测 Assembly-CSharp MVID 21ab08c0-0b65-4f5b-ab63-88900ad7fe31 一致。重开前编辑模式编译、更新、失败均 False，Console error 0。旧菜单警告仍有，实际导入次数未知。protect.csv 1003 项 SHA256 无差异，两份 JSON 与 before 相同。
- evidence/verify-log.txt 记录每次动作发出时的状态，下一行看结果。数字冒号前为 Replay 主房编号，空前缀为 ContinueReplay，首字符十六进制按位 D1 A2 空格4 J8，其余十进制固定步数。字母键为虚拟键盘事件。主房分段起跑，均通过输入到金台进门，未写坐标和进度。
- AC1/2 五门 E、E、S、W、E 空退均回原金台，F1/F3/F5/F7 的 x 为 14/14.90/14.50/17.10，grounded goal saved 真，父房重试保留。核 DoorHint、DrawDoors、SideInput 和 TickSide。FA 首树皮等待失败后重跳取4，返廊 D 自动回。FB 过冲自动重试，斜菇后左刹取6，重入再取不重复。FC 右穿取7，FD 临时台斜菇花弹左贴右蹬取8。FE 乘车近岸1早退，重入无重复，右车失足回 x0.5，重新乘车吃菇远岸11。以上除 FA 外经 E 进入20再 E 回父房。最终袋 1/11/4/6/7/8。FD 失足及花停恢复只核代码与既有机制，未另测。返廊全程步行只测 FA。
- AC3 零收集 F3→F4、F5→F6、F7→F8 实测，F1 Enter 后紧接直选 F3，F1→F2 另据 Route 和 B2 历史。侧房 canopy False，F8 True，核 14 房序、快捷键和墙技限制。未做全章连跑、实键手感或人工视觉签收。
- 失焦时部分回放未生效，重做有效输入。仅在内存克隆 InputSettings 临时允许后台回放，退出前恢复原实例。重开 Forest 后恢复 ResetAndDisableNonBackgroundDevices，GameView 聚焦且 Application.isFocused True，未暂停，原生键盘，回放解除，F1 ready grounded (-17,0.01)，零收集零重试无存点，Console error 0。未改交付资源。
