# 20261222-web-puzzle AC5 独立验收
2026-12-22，/root/webverify，main 8df7aa24 工作树，Windpath.html SHA256 4C2AF0317CA19CEADFF75A857976A3035A22A09D3A9A49A14D53325FCD4D2C9D。证据均在 tools/verify。按 handoff 与 integration 的本地网页范围通过，下述环境限制保留。

* AC1 从项目根运行 node .utmp/ember-workflow/20261222-web-puzzle/tools/verify/compare.mjs，另传同目录 start.json。route 与浏览器首次下载均匹配 Unity Graph GUID 指向的29房、原点、章节、规格、56个启用侧槽及28组双向端点。含 F8/S6 横双与 S8 竖双。抽查 P1 Content.unity 高台 Rise 碰撞体 1943910824 为 8×6。未逐项复核全部场景几何及运行时示意。
* AC2 Playwright 浏览器 file 直接打开，1440×900，board.png。定位选房后双击画布中心可进入 P1。拆开右1与 P2 左1，确认后拖中心向左145px，预览平移 -14，确认后27边，导出 split.json。反向拖回自动预览接通（snap.png），确认恢复 x=0 及28边（joined.json）。其余28房与 start.json 深比较相同，P1 对象与 split 相同。
* AC3 P1 添加机关，鼠标拖 (20,11) 到 (23,8)，Ctrl Z/Y 确认坐标恢复/重做（room.png）。列表选高台，画布拖 (13,16) 到 (12,15)，切回积木后以上两项保留。另测新增地形宽改5，输入 X=-1 被拒，确认删除后列表移除，选保护墙显示只读。
* AC4 实际下载与文件输入。重新导入 split 后再下载 round.json，Node util.isDeepStrictEqual 全量一致。对首次快照分别构造错误 schema、改房宽、重复边、移保护墙、对象名含 HTML、开口错位、1e400、重复房 ID，均显示拒绝提示，下载 after.json 与 split 深比较相同。独立页资源请求列表为空。旧数据18份 JSON 与 evidence/protect.csv SHA256 均一致，rooms.json 33 房，legacy 工作区无 Git 差异。
* AC4 入口隔离验证。提取 studio.html 的 rooms 侧栏和 index.tsx 首个 effect 从 const launch 至 cleanup 前的原始代码，向 about:blank 注入，windpathHtml 使用单文件页面序列化 HTML。搜索框填旧状态，点新路线，编辑房间新增机关，点返回再打开（entry.png），旧搜索内容、新机关与未导出状态保留。焦点在 iframe 内 Esc 保持工作台打开，符合内部取消操作设计。无完整妙搭依赖，未构建或上线，未测真实旧云草稿、旧快捷键共存或线上行为。
* AC5 首轮观察 V1（下文已复验关闭）。960×520 视口实际文档高575，底部确认栏需滚动，见 smallfresh.png 和 small.png。工作区本身 min-height 520，加顶部栏及滚动条。建议桌面使用更高窗口。未完整覆盖所有拖拽组合、刷新提示或跨浏览器。纯网页验证，无 Unity 改动、编译、Play、通关或人工签收。

## V1 定向复验通过，最终基线
Windpath.html SHA256 8EE94AD62D94FB0D88CCB3A3BB305D183B8576EF6F2522B5D857A960ADA3BD99。仅在内存中将首个 minmax(380px,1fr) 还原为 minmax(520px,1fr) 后 SHA256 等于首轮值，确认单文件只有该变化，其他用例复用首轮证据。

Playwright 独立页文档 960×520，入口夹具 iframe 起点 (0,32)、文档 960×488，均无页面溢出。两者点击侧栏拆开，确认拆开按钮在主窗口 (872,476.86)，尺寸 76×32.14，可直接点击。随后预览拼接、确认拼接、进入编辑、新增机关、侧栏滚到删除按钮均可操作。入口夹具返回再开仍保留机关。证据 tools/verify/fixed520.png、fixed488.png。初次夹具复测序列化已挂载 DOM 导致双实例，改用真实 Windpath.html 原始文件文本作为 srcdoc 后确认仅一个房间编辑器，以上嵌入结论均以原始文件为准。首轮离开未导出页面也已实测触发 beforeunload。
