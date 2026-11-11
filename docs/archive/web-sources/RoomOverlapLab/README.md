> 2026-11-02：现行Unity规范已改为42×24整数模块，实际房间不重叠，1×2外框42×48/核心40×45。此工具的旧v5默认值及重叠样板仅供历史对照；手动设置新尺寸后可继续辅助设计。权威规则见[整数规范](../../../implementation/integer-grid-v6-20261102.md)。

# 房间重叠工作台源码归档

正式托管入口：[房间重叠工作台](https://windward-room-overlap-lab.zhhjay888.chatgpt.site)。2026-11-01已发布；[现行规范](../../../design/editor/windward-room-puzzle-authoring-spec.md)与[定稿回执](../../../implementation/room-layout-seam-standard-20261101.md)记录用途、尺寸和用户样板。

本目录是已发布静态版本的源码备份，包含index.html、style.css、geometry.js、app.js，无外部库/素材依赖，不含账号凭据。可直接用浏览器打开index.html；剪贴板受限时使用导出/导入窗口手动复制或下载JSON。也可在本目录运行`python -m http.server 8793 --bind 127.0.0.1`，访问`http://127.0.0.1:8793/`，用完按Ctrl+C结束。该本地服务仅用于复现，长期入口是上方托管地址。

拖房间、空白平移、滚轮缩放，吸附支持1/0.5/0.25/0.125格或自由；右侧改坐标、外框、保护边和镜头。默认“长房＋两小房”展示0.375格保护边重叠；“四房闭环”保留完整外框接边旧对照，正式摆放以现行规范为准。导入[用户8房布局](../../../implementation/evidence/room-layout-seam-standard-20261101/user-layout.json)可复现本次定稿。自动保存仅在当前浏览器/来源本机生效；托管站与本地页的存储不互通，重要布局应导出JSON。

此页不读写Unity资产，不自动连接游戏接口或授予能力，也不是运行验收工具。后续修改应同步维护正式站点和本目录备份，保持原Sites project_id `appgprj_6ae73d27b1008191aa5c62e08864c18c`及当前访问权限；不在源码中保存写入凭据。长期可访问取决于账号/站点服务有效，不承诺永久公开可用。
