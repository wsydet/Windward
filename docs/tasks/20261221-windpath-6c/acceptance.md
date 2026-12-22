AC3 R1 编辑器独验通过。Windward@b79fd5655be1b8df，FrameworkScene，MVID 8cc5a380，非编译非更新，Console Error 0，有菜单归属警告。无项目代码改动。
AC1 静查 WindpathPilot 在初始化前分配 Legacy 与 WindpathPilot 独立目录，旧路线能力沿原计划，旧档证据 a1/a2 来自实施，未触碰真实档。git diff GameResource 仅既有 UI，无旧关或候选变动。
AC2/3 独立 Fresh 实走 v-route.csv，P1/P2 Before 禁旗，x53.82 触发一次，回 P1 限制，再进 P2 可用，共三次过门。v-landing.csv 和 v-before.json 实挥及冲量各两次，落岸 73.69,12.49，保存成功两次。退出 Play 后 Resume 见 v-resume2.json，同 runId 回到 P1 7,7.89，保留事件且禁旗。v-redo.csv 再走 P2 可挥、提交零次。
v-play.json 新档已停留 P1，事件清零。另核 gameplay Direction enabled，仅绑定原生 Keyboard，系统仅 Keyboard 和 Mouse，Game 聚焦，时间 1 未暂停。v-new/v-resume 仅启动中。未构建 Player，未全测，未验美术和人工手感。
Keyboard.all 为继承的 InputDevice.all，计数 2 即原生 Keyboard 和 Mouse，unrestricted=false 为游戏原生键盘选择。菜单警告「菜单归属不合规：根 "Windward" 不是归属根，应为 Ember 或当前项目名」如 Windward/Level Authoring/Register Selected Parallax。
