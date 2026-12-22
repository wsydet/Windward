> **收尾已执行 · 2026-11-11**：[执行回执](local-closeout-execution-20261111/README.md)记录20份正文归档、C1两份缓存及19个空目录清理；历史地址按需要保留短导航，完整正文从[归档索引](../archive/README.md)进入。旧网页源码及Git已归档至docs/archive/web-sources，当前公共启动器位于妙搭工程；以下旧批次pending、路径状态和state文件按当时时点读取。

当前公共启动入口：[RoomTerrainLabMiaoda/Start-Lab.cmd](../Tools/RoomTerrainLabMiaoda/Start-Lab.cmd)。旧启动器随历史源码归档；旧Sites和几何源码已连同Git移入docs/archive/web-sources，日常网页目录只保留妙搭工程。

# 网页维护范围：仅保留飞书妙搭公共网页

2026-12-22 再次确认，[公共工作台](https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3) 是唯一维护和交付入口，包含[新路线积木编辑](windpath-web-puzzle.md)。后续修改从妙搭独立仓库 sprint/default 最新版本开始，以发布回执和公共页实测验收。保留本机历史成果和 Unity 取数工具，不另行维护本地网页。新旧路线分开，妙搭仓库发布授权不延伸至 Unity 主仓库。

2026-11-11用户决定：“网页我们只保存飞书秒搭的公共网页，私有网页不再维护”。本页记录该决定；不自动删除云端站点、草稿、账号、仓库或本机历史证据。

## 唯一维护对象

- 公共网页使用[已交付的飞书妙搭入口](https://h5x3dy9zwd.feishu.link/app/app_17hb7jtcyk3)，历史发布依据见[迁移及发布闭环](miaoda-migration-20261103.md)。本轮未查询线上实时状态、权限或发布版本。
- 本机维护源码为[RoomTerrainLabMiaoda](../Tools/RoomTerrainLabMiaoda)。保留client/server/shared、锁文件、平台配置、嵌套Git，以及维护所需的本地环境文件；环境文件与私有源码仓库不等于用户要停用的“私有网页”。不读取或展示密钥。
- `client/src/pages/terrain-studio/legacy`仍承载迁入的现行编辑器，不能因为名为legacy就删除。Unity资产是关卡采用基准，网页草稿不自动写回或替换正式路线。

## 停止维护的本机旧工程

|路径|本批决定|整理前必须处理|
|---|---|---|
|docs/Tools/RoomTerrainLab|旧Sites工程停止功能开发、依赖更新、服务恢复和发布|现有Start-Lab.cmd仍指向妙搭公共网页，须先迁出或替代其入口；冻结rooms/素材/校准输入及独有来源先拆分保留；完整嵌套Git另保全|
|docs/Tools/RoomOverlapLab|旧几何讨论网页停止维护|现行规范和历史文档仍引用离线说明/源文件，先改为归档参考入口；旧v5默认不能替代当前整数模块及接口版本|
|旧本机8794服务|停止恢复或重装|不运行旧Manage-Lab脚本；本轮未查询或修改Windows计划任务|

“停止维护”已经生效；物理归档/删除仍按原保护边界，先清单、依赖、备份及回退，再由用户确认。当前目录、源数据和仓库尚未移动或删除。[本轮逐文件范围](local-closeout-audit-20261111/web-retirement-files.csv)只是归档与依赖拆分候选，不是已经可执行的整目录删除清单。

## 保留、归档与不确定项

1. 妙搭现行源码/配置和当前启动入口保留维护；空输出壳和可再生成缓存可单独清理。
2. 旧Sites/几何源码与独有数据拟归档后退出日常目录；不能因为相同图片/文件名就删除来源。已采用数据、失败原件、校准和原Git历史仍保全。
3. 本轮没有枚举飞书账号中的其他私有应用，也未核对旧托管站点实时访问权限；不把本机工程分类等同于远端站点已下线。
4. [收尾核查](local-closeout-audit-20261111/README.md)记录本机候选、现行引用与尚缺的执行门槛。该文档决定维护范围，不改玩法、布局、碰撞、路线或冻结设计JSON。
