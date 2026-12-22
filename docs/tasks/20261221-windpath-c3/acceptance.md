# C3 R1 独立验收

对象 Windward@b79fd5655be1b8df。接续实施后的 Play，MCP 读已加载 MVID acb42b1a-010b-4022-a4a6-bb472025c2e2，编译、更新、编译失败均 False。沿用实施末轮普通刷新与主动请求，本阶段无代码或导入改动，实际导入次数未知。

## AC1、AC2 主线定向通过

evidence/verify-*.txt 首行实际输入按 implementation 编码，下一行取样状态，再后为事件和固定步抽样。Replay 重新进指定房并用输入系统虚拟键盘，未移动角色或写进度。原生 Keyboard.current 注入按下和释放 Enter，分别核实各房接续，再在各自出生点重新起跑。空背包。F9 用 B8 full9 原始串，金台 16.52/8.01，Enter 到 21 号 4/2.02，无存点。f9 文件仅截前段和最终状态。源码核对原序、数字/标点键、15–20 支房和贴纸独立，山顶 21–23 才装临时方案并启用冲刺。过章释放风场及会话，S1 复位双资源，方向取轴符号归一，青翼、旗、标记和提示按状态绘制。

- s1c 横冲和右上冲依次开岸，蓝台补翼，36.47/10.02 到达。Enter 到 22 号 4/2.02。s1 为中途截取，s1b 到达时回放尚未释放，以 s1c 为准。
- s2b 右冲、蹬右壁、蓝台松手 80 步、蹬左壁，23.24/16.02 到达。原生 R 回 17/9.01，双满、蓝实金虚、存点保留。r 用 ContinueReplay 仅第二段再达金台，Enter 到 23 号 4/2.02。
- s3 两次 Cloud ride → Cloud jump → 滑翔开岸，到 39.88/8.01，Enter 返 6 号序章。cloud 横冲越云未开台自动重试，cloud2 横冲落云，frame122 后承载仍 wing=0，未跳离不开岸。
- 回放有时序波动。s2 同串一次右蹬高度 4.33 低于成功的 5.82，未存跌回入口，金台没开。第一次 s1 途中截取后向右落空，运行中另排过 Enter，该次不作验收依据。白盒按现行 Enter 换房，未做下阶返程和完整连线动画，几何调整见实施记录。
- hold 按住 Shift 跨蓝台仅一次 Dash，已存未开金台。glide 和 wave 分别滑翔、挥旗代冲均未开台。

## AC4 定向通过

dashFirst、waveFirst 同一步两条键盘事件先按者生效，tie 单事件两键以冲刺优先。dashBusy 冲中按 J，frame150 仍有旗，154 重按后才消耗。waveBusy 挥中按 Shift，158 仍有翼，162 重按才耗翼，strong=True。按住未补发。虚拟键盘与原生走同一 onEvent、输入及动作判定，回放时仅筛选设备。无法区分同一个键盘事件内部的硬件先后。未测真人、多键盘、全部临界帧、八方向逐向量距、全贴纸和逆向穷举。

## AC3 通过

protect.csv 1003 项 SHA256 均匹配，git status --short -uall 对基线新增 Summit.cs 和 meta。退出回放 Play，编辑态 MVID 同上、无编译更新失败、Console error 0，执行 C3 菜单重新进入。初始化中首次探针读空 Trace 抛 Last 异常，仅 MCP 探针。就绪后复查 21 ready=True pos=(4.00, 2.02) grounded=True goal=False retries=0 saved=False sticker=False bag 空，idle、双满、风速零、frame=0、replay=False native=True GameView playing=True，Console error 0，仍有既有菜单归属警告。未修改交付物。
