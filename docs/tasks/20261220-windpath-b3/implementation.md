# B3 R1 实施自检

Windward main 8df7aa24，仅编辑未跟踪的 WindpathTrial.cs、WindpathTrial.Layout.cs、WindpathTrial.json。候选内存模拟，原十房 JSON 前缀逐字一致。保护清单 SHA256 993/993。evidence/impl.json 按顺序记录调参和自检（含早期失败，末段为最终参数）。无正式关、存档、框架变更。初始现场编辑模式。
F6 两辆螳螂均受风，起点挥旗可能带动第二辆，待空车返回。观察与存点均为自由教学，非硬门。F7 右岸高于踏面 4 格，花心升至右岸，右端落下取 9，左侧小阶可跳回。实体载具 WindwardCarrierMotion + EntityTranslationSupport2D，项目自身强弱方向与反冲，白盒自设水平渡线（竖速为零，强7弱6），到端停车，离车且风结束后 0.65 秒空车瞬回，真实支撑不绑玩家，挥旗会短暂腾空再落回。白线为建议挥旗位置。复用 F4 花与风，F7 有意让车上正常右吹高过接应花。回放只用候选 Replay，1右2左4跳8旗，首字符十六进制，其后重复步数，输入受渲染采样影响。
入口 风径/风径候选/B3 试乘 F6 及 森林 F1–F7。原序章仍在 Windward。方括号左右直选，R重试，Enter在金台生效。
MCP Windward@b79fd5655be1b8df 两轮编辑模式 AssetDatabase.Refresh() + RequestScriptCompilation，重载查询各有一次空返回，分别等待至少30秒首次恢复，MVID 76b4de9c-60bf-48de-804d-c906484ac96d → 01141835-b52d-44b0-840f-c89add704d97。已加载 Ferry，isCompiling / isUpdating / scriptCompilationFailed 均 false。首轮 0 错误 22 警告，按菜单归属规则迁移本次新改的两个菜单到产品名后 0 错误 20 既有警告（含原序章菜单）。引擎导入次数未知。
- Replay(11) 06 810 0140 168 510 132 020 810 085 119 510 121 020 地面吹动两车并复位，Checkpoint，登车挥旗反冲落回，frame377 car=9.02/6/True wind=2/5/0，跳离，抵达 x15.70，0重试0收集，空车回 x1。
- Replay(12) 06 110 510 134 020 810 085 198 015，登乘 x-7，重新承载 x-3.92，离车 x0.06，Flower launch 8 dx=0.39，零收集 Checkpoint 和 Arrived x17.19。串尾继续右走到岸下，撤销 goal。欲停金台建议 198 缩为 188~190，采样有波动。
- Replay(12) 06 110 510 134 020 810 085 127 515 145，右跳离车 x2.99，未跳过花，右缘弹 dx2.39 到岸下取 Sticker 9。ContinueReplay 06 212 015 410 035 410 040 返回存点和终点 x16.46。未穷举极限跳、反冲等绕解。
Play 0 错误，20 旧警告。Open(11) 留候选 ready=True grounded=True (-15,1.02)，未再改导入资源。短虚拟键盘自检，低路走回、F7 落空与误吹恢复、旧房和切房回归、最终物理键盘聚焦交独验，未做全量、真人验收。
