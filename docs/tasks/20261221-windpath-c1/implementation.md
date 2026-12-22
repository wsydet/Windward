# C1 实施自检 R1
Windward main 8df7aa24，Unity 6000.5.4f1。仅候选 WindpathTrial.cs、Layout、Mechanics、Canopy 及新增 Branches.cs/meta。原 JSON 和 B8 Forest JSON 都未编辑。
- AC1/2 主房金台 F1/F3/F7 按 E，F5 按 S 下门或 W 上门。Enter 继续主线。支房 E 空手返回，取物后 E 进独立返廊，D 向右出门或 E 返回。Esc 随时退。保存父房存点、重试计数、收集，返抵金台中部，F3 恢复平台。贴纸仅 Play 会话。FE 登车自动接顺风，两段为原螳螂，右车吃斜菇，近岸可早退。FE 近岸存点限本次进入及重试，退出再进从首段开始。返廊用单独布局按房变化，FA 下坡、FD 落井，其余平路。
- AC3 Route 与直达键保留，滑翔仅 13/14。F8 可后续考虑加长，本次未动。未做全量、实键手感或主线连跑。
- evidence/impl-*.txt 为短回放摘录。反射私有 Build(id,false,false) 后 QueueKeys，首行每组首字符为十六进制输入，其余十进制为重复固定步数。1 D，2 A，4 空格，8 J，位或。15–18 对应 FA–FD，191 对应 19 FE，192、193 分别在上一步站稳后 ContinueReplay。FD 有输入时序敏感，花起时向左贴壁、右蹬跳。独立支房回放不带父房，测试门路需从主房实际进入。FA 首轮获得 4；FB 初版过冲落低床重试，改内枝后获得 6；FC 7；FD 8；FE 初版挥旗误吹后车，改分段登车受风，复测 1 和 11 成功。最后一轮只补 FD/FE 提示。门路、父房恢复与主线交独验。
- Windward@b79fd5655be1b8df 初查编辑模式。各轮 MCP AssetDatabase.Refresh() 无 ForceUpdate + CompilationPipeline.RequestScriptCompilation()，MVID b4baa6ab → 8320330e → 8d6a68ec → 0ba95732 → 21ab08c0-0b65-4f5b-ab63-88900ad7fe31。两次重载查询空结果分别等待后第 1 次恢复。末轮编译、更新、失败均 False，Console error 0，旧 Windward 菜单警告仍在，实际导入次数未知。FrameworkScene Forest() 后 Play 未暂停 F1 (-17,0.01) grounded ready，零收集零重试，Console error 0。
