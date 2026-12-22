# C3 R1 实施自检

仅 Assets/Game/State/Development/WindpathTrial.cs、Branches.cs（支房限定 15–20）、Canopy.cs（复用滑翔和旗标）、新增 Summit.cs 及 Unity meta。入口 风径/风径候选/C3 山顶 S1–S3，或 F9 金台 Enter。F1–F3 直达 21–23。S3 金台提示暂止，Enter 返回序章。进房新建角色会话，使用 B7 局部克隆的限次 air-dash；只在山顶开启。以 W/A/S/D + 左 Shift 取归一方向，空向走面向。25 格/秒。仅静台补翼，沿用旗次数适配避免移动支撑回满。试验会话不写正式存档。

白盒沿用 C2 机关坐标和 2/9/16 等高井，下台和两岸只认对应事件，R 依据 saved 重建，不保留未存动作。S1 槽底 y2 平走回起岸，第二段可跳回蓝台或 R。S2 右壁收在 15.6 让金台可从下穿，左壁从 9 开始保证下方有入口。S3 蓝旗时低云退场换高云，近端停 2 秒，单程 2.5 秒。两段判支撑、实际跳起、下落滑翔。按候选现行金台 Enter 换房，没有另造低口下阶或逆向通道；图形为箭头、伞标变金和台面填实，文字显示当前动作，未做完整连线动画。

证据 evidence/impl-*.txt 首行每组头两位十六进制掩码，余数十进制重复次数。01 D、02 A、04 空格、08 J、10 左 Shift、20 W、40 S。展开双位串后 Windpath Trial 对象 WindpathTrial.Replay(21/22/23,串)。旧房仍为单字符。后续为实时状态、事件和每 10 固定步抽样，frame 为双位字符串偏移。动态输入有少量时序漂移。调试样本含中途截取。

Windward@b79fd5655be1b8df 编辑态 MCP 普通 AssetDatabase.Refresh() + CompilationPipeline.RequestScriptCompilation()，实际导入次数未知。首轮 5959217c → cb5c383f，编译中后空返回，等30秒首次恢复，编译更新失败均否，Console error 0，旧菜单警告。s1end、s2b、s3ok 分别到达，均保存、零重试。s3a 过冲后自动重试，缩短横移到 28 步落稳。same 同按先挥，edge 踩台边未存，退出后修正同帧优先和落脚宽度，补高云跌回线。
第二轮编辑态同样普通刷新与编译，MVID 7ae58333，无编译更新失败，Console error 0，山顶警告0。sameEdge2 组合按穿标保旗、已存点，落脚在台内，外沿扩至 ±4.55 静态核对。新增互斥要求后退出该轮 Play。
第三轮键序测试补充：回放指令最高位 80 表示本步先按低 7 位，再发第二次原生键盘状态加上另一动作。95=右跳冲再加 J，8d=右跳挥再加 Shift，1d 同事件双键。dashBusy/waveBusy 则为先后两个物理步。动作后松开 4 步再按另一键。Key.First 追踪实际首按次序，dash 和 wave 为该新按到达前的动作状态。
第三轮 编辑态同前请求，重载空返回等30秒首次恢复，MVID acb42b1a-010b-4022-a4a6-bb472025c2e2，编译更新失败均否，Console error 0，既有序章菜单警告。新增互斥仅候选山顶。InputSystem.onEvent 记录首按，正式动作状态内消费另一动作输入，非行动期间不以持续风场拦冲。impl-dashFirst/waveFirst 两事件首按分别生效，impl-tie 同一事件先冲，impl-dashBusy/waveBusy 两个动作中按另一键均未补发，余量保持至新按；waveBusy frame=158 强风仍存、翼1，frame=160 新按冲刺强风仍存、翼0。Open(21) 交独验。
范围为短定向回放，自检未做全量、真人手感、多键盘、逆行穷举。第一轮通关样本与第三轮互斥证据分开，最终主线衔接、R 恢复与反例由独验复核。
