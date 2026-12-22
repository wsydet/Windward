# C4 R1 候选实施自检

WindpathTrial.cs 主线及 F4–F6，Summit.cs、Canopy.cs 复用互斥与资源提示，Layout.cs 接入原蘑菇 Launched，新增 Ridge.cs 和 Unity meta。入口 风径/风径候选/C4 山顶 S4–S6。S6 金岸 Enter 回序章。仅候选试验会话，不改存档或正式关。

S4 出生高台，环 (18,13)/(29,12) 半径2。S5 出生 (5,6)，为实际弹射调斜菇竖速 17，竖菇 (26.5,5)。沟底或跌过失败线直接回本段，替代步行回坡。S6 84×24 出生上台 (6,15)，左落下路。上环 (24,19)/(42,16)/(60,13)，按实测滑翔每4格掉1格调整，收至 y9 后走下金岸。落沟导风代替斜托，无碰撞蹬墙，低线沉风不按动作判锁。两线均实岸，存点仅落地更新。图形简化箭头与风纹，非完整连线动画。

evidence/impl-*.txt 首行双位十六进制输入掩码后接重复固定步数，01 D 02 A 04 空格 08 J 10 左 Shift 20 W 40 S。展开为双字符串调用 WindpathTrial.Replay(房号,串)。frame 为字符串索引。其后状态、事件、每10行抽样。动态回放允许小幅时序漂移。调试中途截取不作结论。

Windward@b79fd5655be1b8df 初始已编辑态。每轮编辑态 MCP 普通 AssetDatabase.Refresh() + CompilationPipeline.RequestScriptCompilation()，实际导入次数未知。首轮 acb42b1a → e49e1c95，编译中后空返回等30秒首次恢复，非编译非更新无失败，Console error 0、既有菜单警告。4 两次补到再冲约0.34/0.38秒；5 双菇开岸中存；lo 三下环两存到金台；high 三上环四冲落上岸。once2 一冲能落首岸，退出 Play 右移下环至21、43、65，加沉风，缩小导风高度。

二轮编辑态同前编译，空返回等30秒首次恢复，MVID 1bb63333-762f-4f17-99e5-3f0fa911d3d9，编译更新失败均否，Console error 0，有既有菜单警告。新增键盘默认辅助限 S1 已存且未开金岸、空中脚底 x21–26 y5–9，当步实际左 Shift 首按设备 D、无 W/S、水平向右，自动斜上，F7 在 S1 切换，手柄无此键盘事件。assist 第一标水平第二标斜上到达，down 显式 S 斜下不开台。未实测实体手柄、F7 多设备混用。

four 复核双环三冲，lower 下环三次实补、两岸存、到金台，oneDash 同起跳只冲一次跌回出生，upper 三上环四冲无下环到金台。resume 上线早收伞实际穿过下环 (21,9) 时正常补翼，受导风落 x27.67 存，再走下路两段至金台，零重试。正常上下两线触发分离，主动掉落不保证避开全部下环。只做短定向自检，不覆盖真人手感、所有失败位置、极限替代解、原章节全量回归。二轮 Open(24) 留候选 Play 给独验。

## R2 V1 返工
仅改 WindpathTrial.Ridge.cs。impl-r2before 复现纯滑无存点到 x80.80。第二蓝台 x48–56 脚底低于11.6 的下降段加可见沉风，末沟低位导风改向左回送蓝台，高线和实岸保留，无动作计数或资源门。Windward 编辑模式普通 AssetDatabase.Refresh() + CompilationPipeline.RequestScriptCompilation()，导入次数未知，MVID 94468531-4e57-496c-9252-53ae38ea4559，非编译非更新无失败，Console error 0，旧菜单警告。R2 短定向 impl-r2glide 相同纯滑串落第二存点 52.88，持续右移跌回52。r2last 漏第四冲松手回第二蓝台；r2upper、r2lower、r2resume 三上环四冲、三下环六冲、漏首上环转下均零重试到金台。未穷举其它捷径。Open(24) 留给独验。
