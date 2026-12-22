# 20261220-windpath-b5 R2 独立验收 /root/b5_verify
2026-12-21 本地，main 8df7aa24 未提交工作树，Windward Unity 6000.5.4f1。按 handoff AC1–6 短定向通过，未做人工签收。核对 WindpathAirLab.cs 后参照实施串，用 Input System 回放及 QueueStateEvent 按键，不传送角色。evidence/verify-*.txt 首行为实施说明定义的键串，随后为状态与轨迹节选，6end 是 6 的着陆续读，off 接 3，fall 为 G 后续播及重生片段。各房独立 Replay，Enter 单独测换房。
- AC1 编辑器菜单与独立 SessionState、克隆方案和实际玩家及旗 actor 见源码，正交视野至少 42×24。实测 Digit4 和 Enter 1→2→3、4→5→6→1，R 重来。其余数字键共用循环。verify-e3.png 可见完整中文、按键及角色。
- AC2 同地形 E1 二跳步50 速度(10,10)，E2 右上步47 (16.3,16.3)，E3 上冲 (0,23)，E5 右冲(23,0)。分别耗移动，落地恢复。互斥查 Build，长按跳参考实施 holdjump，独测 E6 长按 Shift 两环单冲。未穷举八向。
- AC3 E3 步44 冲、64 挥、113 落地双恢复，抵达后左80步回 x=1.95，goal=False，Enter 仍为 E3，I1 通过。I2 截图见红旗青翼和可用文字。暗收、垂翼、箭、白闪、气流及已耗文字按 LateUpdate/OnGUI 与实测状态对照，未逐帧截图。
- AC4 verify-4 第60步回旗，下降 gravity=1.22，verify-5 三环均回冲并刷新 light=0.85，四冲。两项分别验证，双耗同帧补齐、不叠加及不补跳由 Tick 无条件同分支、spent 和单次上限核对。E6 net 落蓝网 (2.12,-7.99)，R 重试1，G guard=False 重试2，右50步漏环重试3回起点，见 fall。
- AC5 对照实施普通刷新及显式编译记录，现场 MVID 03411a7b-1544-460c-8358-557c2c80c199，编译与更新均否。Console 旧 Windward 菜单警告，结束错误0。本轮无代码变更。verify-protect 1005 SHA256 差异0。六房终点 x 依次 2.46、3.70、15.09、7.54、16.12、15.72，均 grounded goal 零重试，5/6 取最终落地记录。未跑旧房全量或长测。
- AC6 Open(1) 后 GameView 聚焦，Application.isFocused 与 Play 真，未暂停，native=True，device=null，(-16,-1.99) idle grounded ready，重试0，两项可用，waves=0 light=0 gravity=3。未测实体键盘手感。

## R2 AC4 同环双补补验通过
E4 单次 Replay，见 evidence/verify-double1.txt 首行输入及第45–47行。步12右冲，25反挥，42仍在空中 move=False flag=False；接触唯一环 (-4,5)，43 在 (-5.83,5.02) 同步变为 move=True flag=True，light=0.85。步54再次右冲，68再次挥旗，未落地两项再度耗空。步93 waves=2，落金台 (7.16,0.01)，零重试，全程仅一次 Ring 记录。已 Open(1)，GameView 聚焦、Play 未暂停、原生键盘且 device=null，起点着地零重试，Console 错误0。
