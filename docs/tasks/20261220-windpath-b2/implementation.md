# B2 实施自检
仅修改 WindpathTrial.cs、WindpathTrial.Layout.cs、WindpathTrial.json。旧七房原配置保留，内部房号 8/9/10 对应数字键 8/9/0。复用 WindwardMushroom、WindwardDandelion、PlayerLaunchTarget2D，白盒采用自定尺寸、速度、保持帧及旧弹射尾段。连续低床、单向台代替坡道，灰叉表示未开支路，粉钻为本房内存模拟，Status.sticker 仍只代表旧13，新收集看 Trace Sticker 和 HUD。白色花心，绿缘变灰表示停弹。
Windward@b79fd5655be1b8df 确认旧候选后退出。MCP 普通 Refresh + RequestScriptCompilation，查询空返回后等待约30秒首次恢复，MVID a575fb9f-ae77-435f-b513-ead84a7d1515 已加载 TickForest，编译、更新、失败均 false，Console 错误0，有既有菜单归属警告，森林菜单进入。JSON 迭代后普通 Refresh，更新 false，错误0。引擎导入次数未知。
evidence/impl.txt 包含调参过程和最终样本。Replay 首字符十六进制掩码其余十进制步数。按帧输入可能有小幅漂移。
- 8 06 115 510 1110 020 两菇、存点、抵达
- 10 06 115 510 1125 010 花、存点、抵达
- 9 最终花宽3.6，06 115 510 168 510 142 020 中心与右缘抵达。此前 167/166 为旧布局。06 115 810 0120 吹停恢复。06 135 030 135 010 错弹低床走回再次触花。
以上三房抵达均零收集。未测全量、实体键盘、可选绕行、旧房与换房交独验。Open(8) 留候选Play。
保护指纹对照 993/993，旧七房反序列化比较一致。
