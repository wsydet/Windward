# 风径 6C · AC2 制作计划
使用 WindwardRoomProduction 从 PrologueA 和 Adjacent_Ready_Level 逐房创建主题为序章的两份单屏内容。保留旧图、关卡与候选文件。新图和独立入口 ID 均为 windpath.pilot.v1，路径及验收边界见任务 03b。Graph.asset 以 AuthoredWorld 布局，中心 (21,12) 和 (63,12)。独立默认与过门出生加 0.91，含半身高 0.875 和 0.035 落地余量。成对端口 Right/1 ↔ Left/1，P2 After 右口留空不接，止步墙设在 x39–40。P1 溪底按候选 TrialCreek 从 8 降至 6。P2 平地 x12–14 低位触发并换旗，x25–38 单向台高 11.6。
先核门禁与菜单，再在工具根创建计划与图、验证、生成白盒、附加地形、生成预设及独立入口。仅用 Unity 编辑器隔离根做 P1 禁旗、双向过门、P2 授旗前后与重入、复活、冷重启验证。无构建。
已通过门禁和图校验，生成两房和预设。b-validate.json 无占用问题。Fresh 已实启 Ready，P1 起点禁旗，b-start.json 初次保存成功。实走进行中。
Fresh 已实走三次过门，授旗提交一次，挥旗两次，落上高岸。环境死亡请求后 P1 恢复，保留事件。退出 Play 重进 Resume 已恢复原 runId 和事件，仍在 P1 禁旗。证据 b-route.csv、b-landing.csv、b-recovery.json、b-resume2.json。
AC2 R1 已自检，交回独验。详见 docs/design/planning/windpath/phase6c-rooms.md、evidence/b-receipts.json。Play 已停，FrameworkScene 干净。B 试点 55c057eaf5c844248a984649e60e9a66，b-redo.csv 重进 P2 解锁提交为零，仍可挥旗；71a3bd4b7b5d4f3bb351a36aff4d5db9 为另一次新档，b-skip.csv 跳过、止步、折返验证。b-drive.csx 是已执行过门输入，b-skip.csx 包含焦点保护与恢复，邻房控制不靠传送。工具目录其他文件为脚本草案，不能重复建房，实绩以资产和回执为准。预设仅配置捕获、未逐个启动，未验收美术或独立 Player。授权范围内没有额外 C# 变动。
