# F8 横向候选与 F2 树井 R1
Windward@b79fd5655be1b8df 初始编辑态，无候选实例。只修改候选 WindpathTrial.cs、WindpathTrial.Layout.cs、WindpathTrial.Forest.json。F2 单独从 Forest 文件读取，旧 JSON 留给 E19。回放 txt 第一行按空格分段，每段首位十六进制按键，其余为固定帧数，1 右 2 左 4 跳 8 J，可组合。后续为实时 Status 与间隔抽样 Trace。
编辑态 MCP 普通 AssetDatabase.Refresh() 与 CompilationPipeline.RequestScriptCompilation()，实际导入次数未知。首轮 MVID 21ab08c0-0b65-4f5b-ab63-88900ad7fe31 → 6a93f3b4-fbe5-4937-8f4a-46df6388bc0a，编译中后空返回，间隔30s重连第二次恢复，编译更新失败均 False。既有菜单警告。未Play，调整 F2 存点恢复和高度后再次请求相同刷新和编译。
第二轮重载中暂失连接，30 秒后首次恢复，MVID 5959217c-9a99-459a-9e85-5f8cde628a69，编译更新失败均 False，Console error 0，既有菜单警告。Canopy() 启动候选。
Play 进场短暂断线，30 秒后首次恢复。仅 WindpathTrial 定向验证。evidence/tree 与 tree2 为 Replay(4)，0、7、14，先贴右直跳，向左蹬，停稳 25 或 40 帧，再贴左直跳向右蹬。两次均存点并过关。blue 为 Replay(13)，滑翔落蓝台 (0.02,9.01)，再 ContinueReplay(gold 首行) 取环一次二挥到 (33.60,6.01)。noWave 为 Replay(13) 不挥直滑，落低台 (36.63,1.02)，保留蓝旗未通关，交独验从此处测 R 和后续 Enter。Console error 0。未全量、未实键、未穷举绕解，恢复及衔接交独验。
