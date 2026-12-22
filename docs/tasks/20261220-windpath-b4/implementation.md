# B4 实施自检 R1

只改候选 WindpathTrial.cs、Layout、Mechanics、JSON 和新增 Canopy partial/meta。逗号、句点直选 F8/F9，风径菜单 B4。保留数字及方括号，F7→F8→F9→P1 沿用实际站稳 Enter。采用实验 05 Owned/Timed 资产和同样的会话私有字段适配，独立清理。F9 单向高台落稳时撤环、展示风轮及喷口，记录当前造风序号排除首段遗留风，轮心按裁切后的个人风判定。存点重试只建接力段。白盒无正式存档、收集要求或隐藏挥数结算。私有字段依赖目前会话实现，未来版本需再核。

Windward@b79fd5655be1b8df FrameworkScene 候选安全退出。MCP 普通 AssetDatabase.Refresh() + RequestScriptCompilation() 两轮，初始 MVID 0f486923-5eda-4943-8d44-27cf40eeadcd，首轮重载查询空返回后按规范等待恢复，6b5f0555-09e9-40a5-a34d-cba947bfdffc，新 API Canopy 可见。最终 665cb72a-6c94-4434-81b1-5d59b6d4af08，编译/更新/失败均 False，Console 错误 0，曾见旧 Windward 菜单归属警告。之后仅 JSON 调距并普通 Refresh，实际导入次数未知。末次 Play Console 错误 0。protect.csv 993 文件 SHA256 重算差异 0。

## 短定向回放

evidence/*.txt 第一行为输入串，后附 Status 和 Trace 每10步采样及事件。需 Windward 系统焦点及 GameView，Application.isFocused=False 时发现方向输入丢失。每位固定步掩码 1 D、2 A、4 空格、8 J。采样有小波动。
- Replay(13,f8) 补旗，下降倍率 0.10，二挥落 (10.52,5.01)。single8 一挥穿环轻盈过期仍有旗，未落岸重试。
- Replay(14,f9) 双挥存点 (0.82,9.01)，从该位置 ContinueReplay(jet2) 第三挥喷流 2→1→0，落 (18.12,9.01) 停 (18.98,9.01)。single9 同路线一挥失败。jet.txt 为旧低台试调冲过岸的历史样本，非最终配置。
- 早版低台一挥能过已改高，缩短喷流防落岸滑出。未穷尽绕解，未全量、实体键盘或整链通关。留候选 Play 给独验，存点恢复、切房撤销和交付聚焦待独验。
