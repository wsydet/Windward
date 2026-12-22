# Windpath 6A R1 独验

2026-12-21 six_verify，Windward@b79fd5655be1b8df，实施已主动请求编译，独验读到对应 MVID 1f1b5a64-c6fa-42e8-9c23-ee6fd0ed79a7，非编译非更新，前后 Console 错误 0。impl-before 仅四脚本差异，protect.csv 1020 项 SHA256 一致。未改交付物。接手已启动 Play，结束 device 空、timeScale 1、captureDeltaTime 0，已退回 FrameworkScene 编辑态。

evidence/verify.txt 每行指令前状态，读下一行判结果。复用 impl-helper.txt 输入编码，# 直选房间，虚拟键与 ContinueReplay 步长 .02，不改进度。仅短定向，无实体操作、全流程、满袋小屏截图或人工签收。

- D01 通过。行 6–13 未拿 R 保留标记，走下层取 13，R 和重进标记消失且重走不触发，新局行 36–38 重新实收。
- D02 通过。行 1–19 空袋结算、N Esc 取消、Enter 回访补收、重登和 R 再走峰旗仍首次 0 当前 13，N Y 清空回 P1。行 38–44 新局首次 2 枚 9/13，Enter 保留，重访再 N Y 清空。源码独立三行缩放，未见偏好写入。
- D03 通过。行 19–30 空袋金台 E 进 FE，Esc 返回，右 9 步停在 x19.15 下层，左 10 步拾 9，R 回蓝台，Enter 去 F8。箭头和文字经源码核对，未量化误失率。
- D04 乘云通关通过，提示稳定性待修。行 31–35 R 后错过云等待下班近端，双段 2.56 提示跳离，3.18/3.22 跳离并滑翔开台，最终 x39.94 金台。evidence/verify-hints.txt 是 EditorApplication.update 对 SummitHint() 返回值变化的实采，首列 cloudTime，非截图。
- V01 低优，影响 D04。按上述行 34 输入，两次登云均保持静止等高处，预期持续显示随云移动。两段约 1.54 和 1.58 秒均短暂切回岸边等云，1–2 帧后恢复，详见采样行 3–6、12–15。请稳定已乘客提示并复验。

## R2 独立复验 2026-12-21

V01 关闭，D04 通过，D01–03 沿用 R1。Windward@b79fd5655be1b8df，实施已请求编译，独验实读 MVID 8be60349-5cac-480b-bf64-953f2a55982f，非编译非更新。对比 Summit-r1.cs 仅延续乘云提示 0.1 秒及清零，未改运动或跳离判定。保护指纹 1020 项一致。

evidence/verify-r2.txt 首行是接手前自检状态。独验重进 #23、R、等下班云，按 R1 同步长与指令，记录 SummitHint 变化及 1.49–1.65 密集样本。两段 1.54、1.58 均维持乘云，2.56 指示跳离，3.18、3.22 转滑翔，开台存点至金台 (39.94,8.01)。仅 S3 定向复验，无截图或真人测试。

Console 前后错误完全一致，均为两条 MCP-FOR-UNITY ExecuteCode 的 Compiler failed to produce the assembly，来源 McpLog.cs:50，未清除，未见游戏或项目编译错误。device 空、timeScale 1、captureDeltaTime 0，已确认 FrameworkScene 编辑态。
