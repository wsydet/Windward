# AC1 实施回交

Windward@b79fd5655be1b8df，初始已停，FrameworkScene。guard 初次为空。两轮 MCP AssetDatabase.Refresh() + RequestScriptCompilation()，各在域重载掉线后等待再恢复。编辑器程序集 MVID e044cf98 → daef2d02，见 evidence/b-idle.txt、b-compile2.txt、b-idle3.txt、b-final.txt。最新重载后 Console error 0，旧菜单归属警告保留。引擎实际导入次数未知。重载期间技能缺失，初版同步脚本拒绝，修正后框架正式安装，b-skill2.txt 确认 ok，guard 空。

b-wrong.txt 留存四处旧口被 PairProblem 拒绝。支房 Room.asset、Content.unity、Content.asset 调整见 docs/design/planning/windpath/puzzle-alignment.md，原生 Draft 配置、Build 保护边、相机同步、门洞世界位置不变。Prologue/Graph.asset 经 puzzle.csx 真实 Calculate 拖离至零边、逐对吸附、Commit、ValidateJoin 和保存。b-puzzle.txt 记录每对及世界与画板坐标。没有直接写连接。无运行代码改动，WindpathForest 支房判定使用高度和事件，已将弹菇及风向序列化为 -1。

b-validate.txt 初验发现支撑缺失，Forest 子层需独立镜像。b-fix.txt 首次修正 FA FB 后发现 FC Root 为纯视觉，改镜像 Entry 上完整碰撞偏移，b-forest.csx 与 b-fix2.txt。普通 Refresh 后重新打开场景，b-validate2.txt 默认点14、到达点26静态通过，26口障碍0，24状态。最终编辑态 Console 无错误。未进行实走、镜头采样、存档、构建。交独验检查挑战、空返及返回挡板。

## R2 V01

FD 返回时 x39.5154 停在底口右端碰撞接缝，左行受阻。经 b-wall.csx 给 FA、FB、FD 的 Passage 增加可见 ReturnWall，x39..41、y2..8.5 收口，保留完整底口、原有生成边与单向踏面。FA/FB 短阶右端收到 37.75 以便贴墙下落。资产修改仅三份 Content.unity。普通 AssetDatabase.Refresh 后重开。b-wallcheck 中 0 贴墙落底、1 底部向左、2 上行忽略单向台的身体净空均无阻挡。x37.65 踏面重合宽 FA/FB 0.6、FD 0.35。b-wallvalidate 40 静态点通过，26 口无障碍。Console 无错误，交编辑态复验，未代做实走。
