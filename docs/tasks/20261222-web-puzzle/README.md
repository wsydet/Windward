# 20261222-web-puzzle 新路线网页与积木工作台

2026-12-22 Windward main 8df7aa24，Ember 0.35.2，中型任务，本地网页独立验收通过。原 33 关和旧云接口保留。没有提交、发布、Unity 写入或新旧合并。

[直接打开](../../Tools/RoomTerrainLabMiaoda/Windpath.html) · [使用与维护](../../implementation/windpath-web-puzzle.md) · [任务](handoff.md) · [数据](data.md) · [积木](board.md) · [单房](room.md) · [集成](shell.md) · [独验](acceptance.md)

webdata 同步 29 间房与 28 条连接。webboard 和 webroom 实现拆接、移动及布局调整。webshell 接入妙搭源码并生成单文件。webverify 比对 Unity 数据与旧数据保护，用 Playwright 验证文件版及隔离的入口交互。V1 小窗口确认栏已复验。未安装妙搭依赖，未完整构建或验证线上旧工作台。网页几何方案不含游戏物理或完整美术。

[全图](board.png) · [吸附预览](snap.png) · [单房编辑](room.png) · [小窗口](fixed488.png)

本地 .utmp/ember-task-archives/20261222-web-puzzle/evidence.zip 共 27 项逐项核验，SHA256 8D4004183DC5492B4DCF1E2A32E7F1CC9CCD42C740A66B65F7689987804F5782。tools/verify 包含独验快照、JSON 和对照脚本，evidence/protect.csv 记录旧数据指纹。
归档后仅清理本任务临时目录。
