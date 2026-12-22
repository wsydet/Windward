# AC1 实施自检

独立入口 Game.WindwardFlow.WindpathPilot，仅编辑器。单独打开 Assets/Game/Scenes/FrameworkScene.unity，在编辑态调用 Fresh() 新建或 Resume() 使用本次 Unity 会话最近试点目录。菜单 Windward/Windpath/P1 New 与 Continue。调用会主动进入 Play。可跨会话指定 Launch("32位N格式GUID", false) 新建，第二参 true 继续，第三参 true 为旧路线 A。根为项目 .utmp/windpath-pilot/<GUID>/WindpathPilot 或 Legacy，存档在各自 EmberProgress/Windward，使用前校验冲突与重解析点。Status=Ready 才算进入，Root 可查实际路径。进 Play 前先核对编译。

正式 Level 位于 Assets/GameResource/Resources/Config/WindwardFlow/WindpathPilot.asset，levelId 与 graphId 同为 windpath.pilot.v1。独立图关闭全开覆盖，正式初始拥有为空，单房按 Profile 和解锁后诊断处理。菜单继续与确认重开限本次试点，旧目录引用不改。解锁提交后异步保存，确认 SuccessfulSaves 增加并 LastSaveSucceeded 后再退出。无中途存点，恢复在 P1 起点并保留已获事件，P2 回访恢复可用。输入可参考 WindwardForestFlagAcceptance.cs 第 60、214–215 行，限定 gameplay 的 actionMap.asset.devices，结束恢复并移除临时键盘。

门禁 GetTemplateSkillExecutionBlockReason 为空。Unity MCP 普通 Refresh 与 RequestScriptCompilation，首次 MVID 8be60349 → b7528d8b，EmberCodeValidator 指出 Debug.LogError，已改用 EmberDebug。未测导入次数。独立 Player 未构建。B 实测待房间资产。
复编 MVID 8cc5a380-354e-4726-bdce-0dae43c8283d，非编译非更新，Console error 0。旧路线临时根 token af50e2b7abc940d5b09d426cfb8ec423，Launch 第三参 true。新局 Ready 成功保存2次，退出 Play，继续 Ready 保存1次，均为 windward-closure-route-prologuechapter，RunId 4b10597e4c2e4834a27ceaae725d99d0。继续实际能力 drop-through、head-jump、ledge-climb、ledge-hang、wall-jump、wall-slide、air-dash、ground-dash、flag-wave，无二跳。已停止。哈希 evidence/a1.json 新建后、a2.json 续读后供 B 对比。未测旧结算、异常签名和取消、B 实际运行。
