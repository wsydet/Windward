> **历史用途与当前入口校正 · 2026-11-11**
> 本机8794常驻服务是迁移前方案。后续Start-Lab.cmd改为打开妙搭网址，旧站dist已按批准范围归档清理。本轮仅核对启动器文件，没有查询或修改计划任务，不宣称任务已卸载，也不恢复/重装本机服务。
> 当前操作见[规范与操作入口](current-workflows.md)，阶段结论/待办见[历史对账](stage-history-and-open-items.md)。下方原文完整保留，原“当前/下一步/等待”仅表示记录时点。

# 关卡网页本机常驻服务（2026-11-03）

用户授权：解决聊天会话结束导致网页停止，日常打开网页即可使用。

地址保留 `http://127.0.0.1:8794/`，静态根目录仍为 `docs/Tools/RoomTerrainLab/dist`。新增 `serve_lab.py`、`Manage-Lab.ps1`；`Start-Lab.cmd` 改为启动已安装计划任务并打开网页，无需保持命令窗口。

当前用户计划任务 `Windward-RoomTerrainLab-8794` 使用 Python314 的 `pythonw.exe` 隐藏运行，无管理员权限、无密码存储。当前用户登录触发，加每分钟重复触发，IgnoreNew 防止重复实例。无执行时限，电池供电不停止。服务日志轮转写入 `.utmp/room-terrain-lab-service/`，仅绑定 127.0.0.1。未新增对外端口或云部署。

验证时发现仅 RestartOnFailure 未恢复外部终止的 Python 进程，因此增加每分钟重复触发作为主要恢复方式。第二轮故障注入只结束命令行精确匹配服务脚本的一个进程，计划任务在 56.7 秒自动恢复，PID 从 132904 变为 22744；首页、app.js、mechanisms.json、本机 Unity 回读副本均 HTTP 200。详见 `.utmp/room-terrain-lab-service/recovery-verification.json` 与 `task-config.xml`。Python 编译及 PowerShell 语法检查通过。

服务已由任务计划程序启动，与本次 Codex shell 生命周期分离。尚未通过实际注销/重启电脑验证登录触发，以免中断用户现场；已安装并核对相应触发配置。登录当前 Windows 用户后直接访问；关机/注销期间不可访问，进程异常退出恢复可能需要约一分钟。

未改 Unity 资源、浏览器存储、草稿与备份、冻结 rooms.json 或本机关卡副本；未运行 Unity 编译或 Play。卸载自动启动使用 `Manage-Lab.ps1 -Action Uninstall`，保留全部数据。
