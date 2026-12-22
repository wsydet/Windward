# 20261220-windpath-b5 R1 实施自检
新增 Assets/Game/State/Development/WindpathAirLab.cs 及 meta，菜单 风径/B5 空中实验/E1–E6。仅编辑器启用。按 Trial 装配独立 PlayerModule 和角色，运行时克隆 Scheme、powers 及 AirDashSkill，启用原空跳与空冲状态机，原水平冲刺在实验内改为起手锁定八向 23 单位/秒、0.2 秒，无方向依朝向。环按角色中心 2.2 半径单次接触，沿用 B4 私有 _spent、_arrivalUses 适配，有版本依赖。轻盈独立计时 0.85 秒，下落正重力乘 0.1，落地清空。E5/E6 同地形，E6 默认蓝网接住，G 重开切换，网底按 R。屏幕正交至少 42×24。白盒允许跳环绕解。
旧 Candidate 6 Play 安全退出。Unity MCP 编辑模式普通 AssetDatabase.Refresh() 后 CompilationPipeline.RequestScriptCompilation()，编译中后加载新类 MVID edbbb38d-6046-48c4-84a9-e7fcab118740，编译/更新/失败 False，Console 错误 0，有旧 Windward 菜单归属警告，实际导入次数未知。新菜单启动，Play 错误 0。evidence/self-protect.txt 对 protect.csv 的 1005 项 SHA256 差异 0。
## AC1–5 短定向回放
GameView 聚焦，GameObject.Find("B5 Air Lab").GetComponent("WindpathAirLab") 反射 Replay(int index,string keys)，每文件首行连续两位十六进制一固定步，01 D、02 A、04 Space、08 J、10 LeftShift、20 W、40 S，按位或。Status 和 Trace 每4步采样及事件，约 50 Hz，输入调度可漂移。Open(int) 直选，ContinueReplay(string) 续播。
- evidence/a.txt E1 空跳落岸，holdjump 长按不补跳跌落重试。two E2 右上冲落岸。three E3 上冲再挥旗，两资源均耗后落地恢复。
- four E4 晚挥错环跌落，wave 早挥补旗、空冲落岸，dash 双冲过。five E5 漏中环过，chain 三环四冲过。six E6 三环四冲，采样时仍在下降，下一次调用前已核实 goal=True (15.22,-2.99)。held 长按 Shift 两环仅一冲落蓝网。
- 未做全量、实体键盘、所有方向和边界穷举。G 无防护、Enter、切房清理和视觉判读及 AC6 最终聚焦交独验。留 E1 Play。

## R2 I1/I2
旧实验 E1 安全退出后仅改 WindpathAirLab.cs。每固定步更新 grounded && goal.Contains(feet)，仅进入边沿写 Arrived。E3 提示读取两项真实余量标可用/已耗，保留角色形态。上下提示按实际文字宽度超限缩字号，3840 宽下 EditorStyles.label 48 字号估测 E3 顶部宽 1759.31，有余量。
普通 Refresh 后显式编译，状态空返回按规范等30秒首次恢复，MVID 03411a7b-1544-460c-8358-557c2c80c199，编译/更新/失败均 False，Console 错误与具名警告 0。Play 后错误 0。self-protect-r2.txt 1005 无差异。
E3 Replay 见 evidence/r2-in.txt，冲、挥、着陆恢复、站台 goal=True。随后 ContinueReplay 左30、右30、左跳16左20、右36、左80，期间起跳回落生成第二个 Arrived，离台到 x=3.72 为 goal=False（r2-off.txt），Enter 门控静态核对，未物理按键。仅短定向回查。交回 E1。
