# AC2 积木板

改动仅 docs/Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/windpath/board.mjs、board.css，另有任务目录 tools/board/test.mjs。仅网页预览，不修改 Unity。回退时主控撤除入口后移除上述两份新增模块。

右侧列出当前房双向接口和相邻房。点拆开后底栏确认，保留位置。拖房平移连通组，松手后确认，金色空口靠近另一组相对口显示影子，或选相对口点预览拼接后确认。Esc 取消。双击编辑，滚轮缩放，空白或中键拖画布。全图恢复视角，定位可看地形预览。小比例显示编号，放大显示内容。按实际开口投影，按世界整格平移、16:9 模块显示。连接显式逐条拆接。仅支持当前固定端口目录的双向同能力路线。导入需主控先校验目录和数值，mountBoard(null,{getRoute:()=>g}) 返回几何/连线错误或 null。

从仓库根 node .utmp/ember-workflow/20261222-web-puzzle/tools/board/test.mjs 通过。真实29房28边逐条拆开、移动连通组、吸附复原、重复占口及重叠拒绝，错槽、整边及跨度反例。添加凸块碰撞检查时首次整边反例先报重叠，调整诊断顺序后全部通过。Node 16.13.1 在当前环境下 --check 将 mjs 误判 CJS，改用实际 ES module 导入及调用。网页交互待主控独验，不能证明正式拼接与通行。
