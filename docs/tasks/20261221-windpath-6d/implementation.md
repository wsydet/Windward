# AC1 制作和定向验证

设计及坐标见 docs/design/planning/windpath/phase6d-prologue.md。plan/build/core/link/marker.csx 为生产步骤，按阶段执行，请勿重放建房。P3 只登记无 Collider 的恢复标记。P2 Right/1 改为双向并保留授旗要求。静态 validate.csx 五房和八口通过，7 个能力状态。R1 首次编译已加载 WindpathCurrent MVID 998fda60-ccd3-4e67-83ae-048839e70131 与 FreshP3，Console 无错误，保留菜单归属警告。首次直达失败，R2 重新请求 Refresh() + RequestScriptCompilation()，b-compile.json 证明 Analyze seed 已加载且 idle，Console 错误零，导入数未知。随后因 P3 登记缺对应组件失败，补无碰撞组件后启动成功，Console 历史错误保留。

真实虚拟键盘隔离新档 b-go2.csv 从 x94 到 x195.409、y11.29。P3 速度 +8 过桥；P4 入口 -8，蓝台存档，二段逆风中观测 +5、−3、+5；P5 顺风 +8，A+J 后到墙边，蓝台存档，跳至上层未取贴纸。b-lower.csv 退到墙顶，b-lower2.csv 右行落袋，b-pickup.json Collected 和 LastSaveSucceeded 均真、Commits=1。b-end.csv 下一跳落 x200.485,y8.79 的回升阶。所有输入探针已结束、解绑、恢复设备。宿主页文件 1455 导致后续验证暂停。
