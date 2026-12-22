# C4 独验 R1 待返工
Windward@b79fd5655be1b8df Play，实施主动编译后独核 MVID 1bb63333-762f-4f17-99e5-3f0fa911d3d9，非编译非更新，前后 Console error 0。protect.csv 1003 项 SHA256 无差异。evidence/verify-*.txt 首行输入同 implementation.md，逐固定步真实控制器轨迹。各房 Replay 从出生起步，过关后以临时键盘独立按 Enter 确认下一房，再从该房出生重新回放。R、F7 同样以临时键盘发送后移除。
- AC1 定向通过。s3、four、five、upper 依次终点且 Enter 实到 24、25、26、6。旧序快捷键、贴纸及动作优先分支静查。轨迹见先耗后补、无风补翼、满槽不耗，旗单缺与双缺仅核实现。未全回归。
- AC2 部分失败。four、late 均过，late 补至续冲 0.52/0.58 秒落 x39.42，R 回 x5。miss 一冲擦两环次环满槽不补，金台不开自动回。five 两菇开岸落 x35.87，skip 跳过首菇未开岸，mid 蓝台 R 回 x20。lower 三下环六冲两存 R 回 x52，upper 三上环四冲无下存，resume 上路收伞穿下环存 x27.67 后下线完成，均零重试。
- V1 高，AC2。预期不能只滑翔跳过整题。verify-glide.txt 从 S6 初始 0020 0120 05330 0040，满槽擦首上环及末下环，无冲刺无存点无补给，x51.28 y9.82 后第三沟导风 vx14 vy-3，落金岸 x80.80。建议调整自然轨迹并保留实岸。
- AC3 保护通过，最终现场待返工复验。暂留 Play S5 中台，回放解除。
- AC4 定向通过。default 首水平次自动斜上，F7 后 assist=False，off 同输入次水平失败，再按 F7 恢复 True，down 显式 S 斜下。其他房水平正常。事件限 Keyboard 的 LeftShift 首按和同设备 D，排 W/S，手柄独用不触发。未测实体设备、混用及真人手感。

## R2 独验通过
Ridge.cs 的 S6 沉风及末沟回送按高度与速度判断，保留实岸。候选文件时间仅 Ridge.cs 更新，保护清单 1003 项无差异。Windward 新域 94468531-4e57-496c-9252-53ae38ea4559，非编译非更新无失败，Console error 0。
AC2 V1 关闭。verify-r2glide 原串满翼落第二存点 x52.88，持续右移跌回 x52，未到终点。r2last 漏末冲回送第二存点 x53.86。r2upper 三上环四冲落 x79.82，r2lower 三下环六冲两存落 x75.70，r2resume 早收伞落首岸 x27.67 后续走下路至 x75.95，三者零重试。未穷举其他捷径。AC1、AC4 沿用 R1。
AC3 退出后核编译与 Console 再经 Ridge() 新开候选 Play，加载完成 S4 (5,10.02) grounded ready，零重试空包，未暂停，回放 device 空，键盘 native=True，GameView 焦点，Console error 0。
