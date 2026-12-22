# AC4 风径积木独验 R1

Windward@b79fd5655be1b8df，FrameworkScene 编辑态，技能 guard 空，编译更新 idle，运行程序集 bbcda66b-a560-4dbc-99cb-e1a8af121d9d，启动前 Console error 0。编译请求及重载由 AC1 完成。FreshF1 隔离 9dc3a33becd941deac33629e210468a9。仅编辑器。

vGuard.ps1 对照 before、protect.csv，见 evidence/vGuard.txt。14 房身份、内容场景路径与 GUID、格数不变，245 份 meta 和保护清单 1026 项哈希相同。puzzle.csx 核对 Calculate 原预览、移动及增边数量、双向和目标、Commit 后 ValidateJoin，初始拆到零边，b-puzzle.txt 13 次各增 1，横向 9 对槽 1，纵向 FA FB FD 槽 4，FC 槽 3。b-wrong.txt 四旧口均拒绝，b-validate2.txt 14 个出生与 26 到达无障碍。未重复改图。

vRun.csx 临时虚拟键盘。K 空格，J 挥旗，A/D 左右，@ 秒，<> 为相对 X，~ 为世界 Y 下限。vRUN-*.csv 分段采样，命令以 held 为准，.frames 为实际主相机渲染事件，vAnalyze.py 生成 vStats.txt。停顿或尝试失败后沿用同一次隔离、原位置输入，超时文件保留。图像 vContact.jpg 为原生截图缩略，文件名帧为异步请求时刻。

- 203423686、203452055、203519770、203538921、203552819 以 210 为原点。FA 首次空返、重入、贴纸 4、左端落底。短跳过不了挡板，满跳站到短阶上若立即向左会越过落口，实走跳过挡板一直向右到 x39.5 后等落稳，再向左贴挡板下落成功。F1 到 F2。
- 203612442 以 252 为原点，经 F2 到 F3。203636358 至 203822828 以 294 为原点。墙跳后上 FB 首次空返，重入后斜弹，203806805 在 x31.4 改向右，约 0.25 秒后向右挥旗，回踩内枝取 6，左端下落向右返回 F3，进 F4。
- 203853372、203915814 以 336 为原点，F4 走至花前须跳，上 F5 经 FD 空返。203937817 以 378 为原点，再上 FD 取 8。
- V01 阻断 AC4 FD 返程。203959240 左端下落后 D>33 DK@.32 D>39.5 停 0.8 秒再 A，x417.5154 y26.89、Landing_Bottom_4 右端接 Bottom_1_Gap0，连续左行停滞，204031170 再 A 5 秒不动。预期沿平地可左行。204043247 临时 AK@.08 短跳绕过，回 F5 后下 FC 空返。204105882 再下 FC 取 7，左端落底右行连跳回 F5。待修复后复验。最后 SuccessfulSaves=12，LastSaveSucceeded=true，隔离快照 5、4、6、8、7 各一次。可由 WindpathPilot.Launch("9dc3a33becd941deac33629e210468a9",true) 复验读档。
- 13929 渲染帧、20 次交接，固定轴偏移 0（阈值 0.0001），半高 11.8125，实际换房前固定，帧间速度与身份见 vStats。0.1 倍速 FA 上行换房/首动/收敛 975/975/1228，X=231，Y 12.1875→36.1875；F1→F2 5656/5656/5883，X 231→273，Y=12.1875。中心短暂越屏，慢速分别 58 帧 1.328 秒、12 帧 0.408 秒墙钟时间，抽帧有角色被边缘裁切，未见露白、错误邻房或斜切。未覆盖全部遮挡、序章主路、全部逆向、死亡恢复或人工体验。
- 退出后 FrameworkScene 干净，idle，guard 空，Console error 0。R1 因 V01 未通过。


## AC4 R2

FD 使用原隔离档 Launch 续玩，F5 检查点恢复，五枚贴纸 5、4、6、8、7 已在快照。启动中提前读取一次进度报无可编辑会话，就绪后读取成功。204351028 走完 FD 挑战原路至左端落下，右行越过挡板 D>38.45 贴墙，等待 0.9 秒落稳于 (416.485,26.89)，只按 A 到 (413.371,20.674) 自然回 F5。贴纸 8 提交 0，成功保存数保持 1。V01 在 FD 通过。R1 更正 J 为挥旗。

维护源和安装 .agents/skills/windward-create-room/SKILL.md SHA256 均为 6840B50653A97CD6FCB536D9F42B761BDBBE24218C2D3700111855A51A2D92F4，guard 空。vGuardR2.txt 再核 14 身份、245 meta、1026 保护项均一致。原生 Calculate 内及 Commit 写入前均调用 ValidateJoin，提交另验指纹与重叠。

vStatsR2.txt 1426 主相机帧，X=399 偏移零，角色中心离屏分别 8、13 帧。Graph.asset 只读复核 13 条双向，9 对横槽1、3 对上下槽4、1 对下上槽3。FD 后 manage_editor 返回 Exited play mode。随后 vGraph.csx 查询时 127.0.0.1:8080/mcp 传输失败，无待编译改动，每间隔 30 秒重试，第1次查询 idle、第2–10次指定 Windward@b79fd5655be1b8df 均失败，停止依赖 MCP 操作。需用户确认 MCP 状态。未能追加 Unity 重读、退出后 Console 或 FA FB 修后实走，AC4 待验。

### R2 连接恢复后补验

用户确认服务恢复后定向选择 Windward@b79fd5655be1b8df，FrameworkScene 干净，编译及更新空闲，guard 空。进入 Play 前 Console 有 2 条断线历史 WebSocket Connection failed。vGraph.csx 由 Unity 重读，逐房 ValidateJoin 成功，evidence/vGraph.txt 的 14 个外框均为 42×24 且与图中原点一致，全部 13 对双向连接与 b-puzzle.txt 逐项比对无差异。vGuardR2b.txt 再核身份和保护清单无变。新隔离档 c63c4df7b805410fbab68cdfe61b3597。

- FA 205756370（原点 210）取 4 一次，走到左端下落，向右跳过挡板至 D>38.45，停 0.9 秒落稳 (248.485,26.89)，仅 A 返回 F1。后续 F2 失焦，205844006 同样未收到按键，留存超时记录。205910960 起采用 vRunFocus.csx 临时设置输入焦点，实走至 F3。读取焦点名称的辅助查询曾遇空窗口，未影响轨迹记录。
- FB 205921347（原点 294）从 F3 上行，斜弹右挥旗取 6 一次，走左端下落，同法跳过挡板，停稳 (332.485,26.89)，仅 A 回 F3。累计成功保存 8，快照含 5、4、6 各一次。见 evidence/vStatsR2b.txt 共 4396 帧，FA 和 FB 切镜 X 偏移零。205910960 在 F2→F3 混合中结束，完整横切见 R1。仍有短暂离屏，未宣称全程可见。
- 恢复原输入设置 ResetAndDisableNonBackgroundDevices、PointersAndKeyboardsRespectGameViewFocus，倍速 1。退出后 FrameworkScene 编辑态干净，idle，技能 guard 空，Console error 仅先前 2 条 MCP WebSocket 断线记录，无新增错误。V01 三房定向复验通过，AC4 在本轮编辑器范围内通过，其他边界沿用 R1。
