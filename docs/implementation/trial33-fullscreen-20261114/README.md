# 三章增强泛光全屏试玩包

2026-11-14。用户在后处理任务收束后另行要求“打个包出来我实机试玩，记得要全屏的”。本轮仅制作 Windows 本地试玩产物及必要启动检查，不重新打开已收束的校准、全图验收或暂缓房间任务。

交付目录：`C:/Users/wuyu/Desktop/Trial33-20261114-01`。旧桌面包保留，新包不带旧存档。

## 启动与内容

- `Start-Menu.cmd`：正式主菜单与三章32房路线，独立存档在包内 `Saves/Formal`。
- `Start-Rooms.cmd`：33房选择器；每次逐房试玩使用 `Saves/Rooms/<房间>/<时间>` 独立目录。28为山顶 MoveWithCloud，12为额外保留的 FallingMantisApproach。
- 两个入口都使用原启动器，明确传入 `-screen-fullscreen 1 -window-mode borderless`。项目设置为 FullScreenWindow / defaultIsNativeResolution=true，使用显示器原生分辨率。
- 包含当前三章正式增强 Bloom、背景开启、Host 生命周期接线；沿用全能力临时试玩安排，二段跳仍禁用。正式参数以[已收束回执](../post-processing-replication-20261114/calibration-v2/README.md)为准。
- 保留完整目录，不能只复制 exe；不直接混用旧包存档。

## 构建与检查

通过 Unity MCP 主动请求编译，确认域重载完成、无编译/更新及编译失败，Console 错误/警告0，才发起构建。无源码、场景或 PlayerSettings 修改；原无边框全屏配置已经满足要求。[编译与设置](compile-and-settings.json)

[构建结果](build-result.json)：Windows64 Development Build，`build-dd2e086552` 成功，111.155秒，221.58MiB，0错误/0警告。[40个场景](build-scenes.json)含原构建引导、三个当前章节宿主及33份内容。构建状态查询曾超时一次；等待30秒后同一任务恢复查询，没有重复构建。

桌面复制后406个文件全部SHA256一致，总232574727字节。[复制结果](desktop-copy.json) · [包文件指纹](package-manifest.json)。九项源文件（项目设置、试玩规则、引导、三套Profile、三章Host）构建前后哈希全部不变。[保护复核](source-protection-after-build.json)

独立Player使用工作区临时存档库运行启动检查，主菜单、序章正式进入、实际 FullScreenWindow 模式和正常退出通过；本机实际3840×2160，退出码0，运行错误/警告0。结果见[启动检查](smoke-result.json)、[主菜单状态](smoke-menu.json)、[序章状态](smoke-prologue.json)。检查用的自动驱动不加入交付启动参数，测试存档未复制进包。

首轮后台启动检查中的 ScreenCapture 请求产生 `Failed to capture screen shot.`，保留[失败记录](smoke-capture-failed.json)；不作为有效截图。随后取消截图请求复核启动与全屏日志。没有用后台截图失败扩展为后处理修复或重新校准。

## 范围

山顶左下/底部美术覆盖缺口未修复；FlyingMantis、TravelWithMantis仍按原决定暂缓。本轮不代表逐房玩法、手柄、长时间或正式起点到结局的连续验收。未升级框架、修改地图、复制旧存档、提交、推送或发布。
