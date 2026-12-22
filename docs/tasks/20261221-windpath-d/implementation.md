# D 实收路线 R1

Windward@b79fd5655be1b8df，初始 FrameworkScene 编辑态干净，非编译/更新、编译失败 false、Console error 0，加载 MVID a36c6e35-133e-43dd-b3b3-14e4f912f1fe 与 C5 一致。仅候选 WindpathTrial.Launch。Play 切换暂时断线，无待编译修改，30 秒首次重连恢复。无代码或资产修改，无刷新、手动编译、全程序集测试、正式存档操作，导入数未知。

## 证据

evidence/run.txt 逐步日志，BEFORE 后为该指令发出前状态，结果看下一行。STOP 表示保护条件未满足而未发（例如未到金台）。无冒号仅观察。房号依次 6 7 1 2 3、8 4 5 9 10 11 12 13 14、21–30，支线 15–19，返廊20。房号仅校验，未用于选关。ContinueReplay 每组首位十六进制（山顶两位）后十进制固定步数，14 号无空格长串为原始单字符逐步。01 D、02 A、04 空格、08 J、10 Shift、20 W。字母指令单独虚拟键盘按下并延后移除。初始 P1、P2 输入波动，P2 第一次 R 前起将 captureDeltaTime 从 0 暂设 0.02，timeScale 1，未写角色状态。S3 末次从云周期起点 cloudTime ≤ 0.06 起播。见 run-helper.txt。无实体键盘、帧率覆盖或 HUD 裁切验收。

## 结果

同一 Play 从空袋 P1 实走 23 段、5 支房、返廊到父房、S8↔S9 和 S10 结算再 Enter P1，重访至 P5。P5 13，F1 10、5，FA 4，FB 6，F5 12，FC 7，FD 8，F7 9，FE 1、11。F1 取10后 R 保留，取5后跌落复位。F2 蹬墙、F3 蓝台 R 后开踏板、F4 花、F6 乘舟、F7 右侧落岸下左取后 R、F8 补环后二挥、F9 补环存点喷口、S1 水平及斜冲、S2 蹬墙、S3 两段乘云、S4/6 连补翼、S5 雪菇、S7 控高均抵达。能力禁用边界结合源码，未逐键反证。S8 依次挥轮、穿环再冲真蹬、控高、弹菇，0–4 层分别 R 恢复。S9 初按 S 留房，离开再回木台按 S 回井顶，重新两跳上行。S10 实收结算 11 枚，R 后仍已结算再过旗仅一次记录。零收集全程交独验。

## 建议

- 中优先级。Enter 返回序章沿用结算和背包，P5 再次显示 13，触碰再次提示，背包仍 11。建议标明同会话回访，统一已收贴纸显示。若期望新局需单独确认重置语义。
- 低优先级。F7 右走过量从 x20.04 越界回蓝台，缩短至 x19.68 可下到贴纸层。建议右沿加强落点提示。S3 跳云需等待近端，错时落空后可恢复。旧 F6 双车路线不适配当前风舟。上述不判硬阻塞。
- 结算检查基于状态、Trace 与源码，未做真人手感和跨会话持久化。初段漏键与采样有关，建议实机补测。

## 现场

退出前 [{"captureDeltaTime":0,"timeScale":1,"device":true,"k":"Keyboard:/Keyboard","isCompiling":false,"isUpdating":false},[{"type":"text","text":"{\"success\":true,\"message\":\"Retrieved 0 log entries.\",\"data\":[]}"}]]
MCP 内存代码退出调用被安全检查拦截，改用标准 manage_editor stop 成功。退出后 {"isPlaying":false,"isCompiling":false,"isUpdating":false,"scriptCompilationFailed":false,"dirty":false,"captureDeltaTime":0}
