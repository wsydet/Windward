# 01 白盒制作记录
Windward@b79fd5655be1b8df，编辑态完成并释放给主控。阶段为静态自检通过，实际输入、过门镜头与动态恢复、人工体验待验。evidence/01*.txt 为 MCP 实录，tools/01 中带 6d、seams、puzzle 前缀仅为历史参考，其余为本次制作记录，不可盲目重放。
- guard 通过。Production.CreatePlan 创建 Forest/F6 F7 F8 F9 FE，F5 仅加右1与同步触发、保护。原 13 边不移除，五次 Calculate → ValidateJoin → Commit，逐边新增1，19节点18双向。F5 ↔ F6 ↔ F7 左右1，F7 ↔ F8 高侧口0（项目从上数），F8 ↔ F9 侧1，F7 上4 ↔ FE 下4。F7 与 F8 踏面16，F8 内侧17保留试玩起跳高度。原点详见 01verify，GUID 见 01validate。
- 项目没有已实现的双屏横向版型，首次 GenerateContent 明确拒绝。新增独立 Forest/Camera2x1 制作模板，沿用空房镜头注册、边界、空 Grid 并用 ConfigureRoom 设置84×24，独立身份，不加入图。正常以同尺寸镜头 GenerateContent 生成 F8，重开核对镜头范围和组件引用。五房均 BindGraph 与 CreateDefaultTrials，白盒回执见 01receipts。
- F6、F7、FE 沿用 FW。F8 左口 FW，起台翼标 windpath.f8.glide 解锁 Glide，右口及 F9 为 FWG，无冲刺。F6 空载螳螂、风舟与两台分别绑定；F7 低花、9和高口梯；FE 乘坐风场、两个螳螂、侧菇、1与11和低廊；F8、F9 环、蓝台与落脚台，F9 轮、喷口、安全参考点。白盒提示使用符号。低路实体返程实际可达性、F9 防护手感仍待实走。
- 配合02补充字段，已主动普通 Refresh + 请求编译，域重载 MVID 从 2a23a09f 到 056568a1，确认空闲与 dockCheckpoint 字段加载，Console error=0。保存重开检查 F5 和5新房所有入口、出生、检查点支撑、接口障碍为0。能力状态47。最终 Console error=0。未触碰旧路线、未提交，未执行 Play。若返工请按实际差异仅定点编辑，避免重复运行 plan/join 或整体覆盖。

## T03-1
仅变更 F7、F6 两场景及白盒回执。保留复位船、花、码头、上船踏面高度及跨度，收短踏面下方实体墙并以同高单向板承接。F7 入口上板局部 x6.25..9 y9，返程 y4.5、6.8 的两踏板交叠，向左靠墙后起跳即可上穿。F6 岸板 x14.5..17 y7，返程踏板 y4.6。保存刷新重读墙至船宽 3.25/3.5。FE 仅核实返程沿线单向板，无同类实体夹口。01returncheck、01returnvalidate、01returnreceipts、01returnconsole。检查三房默认点与端口支撑、障碍 0、能力状态 47、Console error 0。编辑态交回，实际跳回与正向复验由 03 续测。
