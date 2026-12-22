# AC4 网页集成自检 /root/webshell

修改范围为 docs/Tools/RoomTerrainLabMiaoda 下的 client/src/pages/terrain-studio/{index.tsx,studio.html,windpath/shell.css,windpath/shell.mjs}、tools/build-windpath.mjs 和 Windpath.html。只增入口，未写旧数据、legacy、旧草稿、Unity、服务、发布或依赖。

从仓库根运行 `node docs/Tools/RoomTerrainLabMiaoda/tools/build-windpath.mjs` 生成 29 房 28 连接单文件，每次改模块或导出 route.json 后须重跑。Node 16.13.1 验证内联脚本语法通过。运行 `node .utmp/ember-workflow/20261222-web-puzzle/tools/webshell/check.mjs` 通过 3 组合法值（含断开与新增平台）、12 组拒绝值（含 parts、points、保护对象、身份、接口、占口、重叠和 HTML），内联数据与离线资源检查及入口标识断言通过。index.tsx 和 studio.html 的 git diff --check 通过，Git 提示 index.tsx 后续可能转换 CRLF。

双击 Windpath.html 或在旧版左栏顶部“新路线 · 29 / 积木拼接”打开。入口静态核对 .rooms 为 222px 纵向弹性栏，#room-list 内滚动，workbench-layout.ts 不移动入口。iframe 使用同一份 HTML ?raw，关闭保留 DOM，父窗口阻止对话框键盘事件冒泡至旧编辑器。房间和拼接共用内存快照，撤销上限 100 步，JSON 上限 8 MB，每房限 2000 对象。导出后仅知浏览器已收到下载请求，不能确认写盘。刷新提示受浏览器交互策略约束。

待 AC5 浏览器独验。建议检查导出、改动后导入、撤销和重做、断开连接后重开、旧版入口关闭重开与旧状态保留。当前没有 node_modules 与 Lark 预设，未执行妙搭 TS 构建或上线验证。纯网页改动，无 Unity 测试或编译。

## AC5 V1 回修
仅将 shell.css 第二行最小高度从 520px 调成 380px，960×488 内预留 108px 给实际约 54px 的顶部栏，保留两种模式侧栏 overflow:auto。单文件已重新生成，29 房 28 边，自检 3 组通过、12 组拒绝及内联检查通过。浏览器实测由 AC5 复核。
