# R1 实施自检
仅新增 Assets/Game/State/Development/WindpathIntegrationLab 主文件、Layout、Canopy 及 meta。入口 风径/B7 能力整合/E13–E19。沿用 B6 会话、克隆方案、输入、滑翔与八向冲，关闭二跳。E18/19 只读 WindpathTrial.json 的 7/13 号，复用候选台面、续旗规则及资产。未改正式内容或提交。

Windward@b79fd5655be1b8df 初始编辑模式。两轮 MCP 普通 AssetDatabase.Refresh() 与 CompilationPipeline.RequestScriptCompilation()。首轮状态空返回等待30秒后首次重连成功。新类已载入，MVID 4b8c79ab-41ed-4549-94df-ec1862daa011 → bc42e076-c504-4d4d-8d10-f7c683b1fc81，两轮 compiling/updating/failed 均 false，Console 错误0，末次 Play 错误0。导入次数未知。protect.csv 1009 SHA256 差异0。首轮 E16 正式角色 Accepted 自动补旗，第二轮用弹射前余量还原，另增 F8 ring 轨迹字段。早期失焦时方向动作可能为零，诊断中一条 MCP 动态查询缺少扩展方法，未写工程。聚焦后重测。

## 复现与结果
GameObject.Find("B7 Integration Lab").GetComponent("WindpathIntegrationLab") 反射 Replay(int room,string keys,bool alternate)，需 ready 且 GameView 有焦点。evidence 下指定 txt 首行是压缩串，每段前两位十六进制键码、剩余十进制重复步数，展开连接后传入。01 D、02 A、04 Space、08 J、10 左Shift、20 W、40 S，按位或。各串独立，自动重试加载时勿开始下一条。动态更新会漂移。其余试调文件保留。
- AC1 e130/e131 首轮同串双耗一次取环均零重试过岸。100 步 x=4.94 高 4.09/4.97，轻盈时滑翔 -0.85，普通 -2.5。single 单冲耗尽第65步补冲保旗。E13 以 Ring 事件为准，ring 布尔仅 F8。
- AC2 chain 第60步滑翔，66水平冲，78再展，112挥旗，120再展，零重试到岸。combo 右上冲触顶重试。
- AC3 e150/e151 首轮触墙双零，蹬墙后仍零/双满并到岸。m0/m1 二轮真实红菇弹射两次，保留档始终零，恢复档首次双补，第二次仍各一。e170/boat2 风舟登舟不补，连续承载5步保留/双补，跳回站稳第二次仍各一。恢复档事件每次重新触发可刷，不能叠加，单纯持续站立不重复补。E16/17重点取触发样本，未验证完整过岸。旗适配依赖正式会话私有字段。
- AC4 e180/e190 原路一挥/两挥含 Recharge 均过岸。e181/e191 加能力后零挥到岸，F8 未续旗，允许绕解。
- AC5/6 切房后 Open(13) 留 Play，原生键盘交独验。未做全量、实体手感、全部方向和重复蹬墙，键盘导航与最终聚焦由独验确认。
