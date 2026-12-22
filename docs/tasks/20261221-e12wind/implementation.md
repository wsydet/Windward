# R1 E12 实施自检

仅改 WindpathGlideLab.cs。菜单 风径/B6 红旗滑翔/E12 控风，按 6 直选。E12 风区 x=-9..13，脚高 ±9，按住 9 格/s，上冲减速 36 格/s²，出区沿用滑翔。红刺按角色身体内缩半宽 .28、高 1.65 和下缘斜面判定，旗面不计。左段练习，右段过刺，金台 x14。E9 原 5.4 逻辑保留。self-protect.txt 1007 项差异零。
通过 B6 Glide Lab 上 WindpathGlideLab 反射 Replay(12,keys)，首行十六进制输入每两位一步，01 右 05 右空格 00 放开。有调度漂移。首轮 hold.txt 第78步撞刺，reopen.txt 第54→55步 4.7→9 再展，118步落空重试。cross2.txt 第57步松开脚高2.17，69步3.21，零失败落金台。cross.txt 是初调中间采样。首次 Play 检出 Canopy 风线未初始化异常，已修复，首轮截图不作最终依据。
两轮均通过 MCP 普通 AssetDatabase.Refresh() + CompilationPipeline.RequestScriptCompilation()，首次空返回后按规范重连一次。最终 MVID ab4e88f0-047f-4c06-b6af-89f16e28b9fa，编译、更新、失败均 False，编译后与 Play 后 Console 错误0，原 Windward 菜单警告保留。实际导入次数未知。final-cross.txt、final-hold.txt、preview.png 为修复后复验。仅短定向，导航及原生键盘交独验。
