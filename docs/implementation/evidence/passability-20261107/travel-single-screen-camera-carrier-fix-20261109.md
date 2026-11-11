# Travel 单屏定义、载具与通用镜头修复（2026-11-09）

按用户纠正，TravelWithMantis 已改为真正的 1×1 房间：RoomDefinition 的 PortGridSize/AuthoringSize=(1,1)，ConnectionBoundary=(170.5,136.5,42,24)。没有保留单独镜头覆盖。正式章节、FW 分支与诊断入口引用同步。

## 改动与保护边界

- 原 RoomId、场景 GUID、出生点、检查点、机关位置、地形、实体/伤害碰撞保持。371 个场景序列化块全部保留；仅改镜头、镜头触发区、端口身份和载具排序覆盖，Tilemap 块与修复前逐字一致。镜头触发区是 Trigger，不是实体地形。
- 原 Right/2 → travel-upper（中心212.5,155，范围151.5–158.5）；Right/3 → travel-lower（中心212.5,145，范围141.5–148.5）。使用已有 retained Opening 表达原坐标门洞，避免缩为1×1后非法槽位或移动地形。Crossroad Left/5、Left/6 对应端同步为保留开口，四张图的引用同步，实际门洞位置不变。详情见 travel-single-screen-definition-20261109.json。三张当前有效图校验通过；历史迁移图原有其他失效端口保留，不宣称该历史图整体有效。
- 载具 SpriteRenderer 从 Default 改为 WW_WorldObjects/order 0，修复背景遮挡造成的“悬空”。没有新增站立碰撞体。
- WindwardRoomCameraPolicy 通用逻辑按房间逻辑边界和宽高比适配视野，再约束整个视口。单屏固定；长房沿长轴跟随，完整视口留在房间内，窄比例也不越界。没有修改设计 JSON 或框架包。

## 验证

1. 最新编译/域重载完成，MVID=dba7ab5f-d70c-4db1-8548-db3313a5ad84；编译错误0。原 Probe 日志规范警告仍存在。证据 travel-camera-display-fix-20261109-compile-final.json。
2. 严格测试预检 issues=[]，FW Profile，无事件灌入。真实按键从右侧检查点登上原生螳螂通过，HasRider=true、100生命；载具启用且可见，镜头中心(191.5,148.6875)。见 travel-single-screen-test-entry-20261109.json、forest-start-20/TravelSingleScreen-r2-board.json、travel-single-screen-test-20261109.png。
3. 正式 ForestChapter 配置的生产 additive Load/Wake、镜头注册与显示集成通过，见 travel-single-screen-formal-loading-20261109.json、travel-single-screen-formal-20261109.png。此项在隔离存档中调用正式加载链并激活镜头，玩家仍在 FirstStep；不算从章节入口实走到 Travel，也不算 Travel 全路线通过。
4. 通用镜头数学矩阵288项全过，包含1×1/1×2/2×1/2×2、v5/v7、多种宽高比与目标越界。运行时24项全过，包含现有 Crossroad 1×3及仅内存2×1镜头夹具，未改实体房间。见 long-room-camera-bounds-20261109.json、long-room-camera-runtime-20261109.json。
5. 正式集成初次使用 CinemachineBrain.ManualUpdate 出现调用模式错误；该诊断调用错误不属于编译错误，最终成功记录单列。此前 travel-camera-display-fix-* 的独立覆盖方案和失败加载截图已被本报告及 travel-single-screen-* 最终证据取代，不作为最终通过依据。

## 通关状态与交接

本轮只关闭单屏定义/镜头越界/载具显示缺陷。Travel 完整新路线仍需人工实走确认；不提升全项目通关结论。FlyingMantis 保留用户“不可通过”，序章 C 保留用户“可通过”，JumpMushroom 留给用户测试。原连接方向历史仍保留，新旧端口键通过上述映射追溯，不伪造新的物理连接复测。

测试入口使用 ThreeRoomRetest20261109/TravelWithMantis/Level.asset（严格 FW、非 review）；最终正常帧时、真实键盘、无自动输入交给用户。人工交接状态见 current-state.json。源文件备份位于 .utmp/travel-camera-display-fix-20261109/。制作回执保存在 docs/implementation/room-production/wwr-forest-dfbe1907e814fd54/。

停止验证 Play 时编辑现场恢复曾提前运行失败；确认进入 Edit 后重试现有恢复方法，已恢复 FrameworkScene，无场景丢失。制作回执：docs/implementation/room-production/wwr-forest-dfbe1907e814fd54/20261109T1258386882742Z-handoff.json。66个源关卡文件本轮仅Travel场景及Travel/Crossroad定义改变。

最终人工入口已就绪：独立新测试存储8dd9eac6c1cd4e5fbad3e408d415191b，Play运行未暂停，真实FW（挥旗可用1次）、100生命、原右侧检查点；正常帧时，虚拟输入已解除，Game已聚焦。见travel-single-screen-manual-handoff-20261109.json。交接后未再修改导入资源。
