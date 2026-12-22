# AC1 只读数据导出
20261222-web-puzzle /root/webdata，主交接 handoff.md。交付 docs/Tools/RoomTerrainLabMiaoda 下 tools/export-windpath.mjs、client/src/pages/terrain-studio/windpath/route.json。只读 Assets/Game/Development/Windward/LevelAuthoring/Windpath 的 Prologue/Graph.asset、对应 Room.asset 和 Content.unity、meta，按 Graph GUID 顺序排除两份相机样板。无 Unity 变更、网络、提交、部署或旧数据写入。

在妙搭目录用 Node 16.13.1 执行 node tools/export-windpath.mjs 两次，SHA256 均 B3D02B8976C988150479DF70DE35E3F4D89A5544269BD25A46BA4DC8EE558426。自检 29 房 ID 各异，26 个单屏、F8/S6 横双、S8 竖双，56 启用口全部唯一占用，28 双向边端点锚点一致，场景 GUID、对象 ID、房内边界通过。对象 567 个，其中 100 实体、148 单向、177 保护墙、52 机关、29 出生、32 存点、11 贴纸、8 提示、10 危险区。未运行 Unity、浏览器或验收其他模块。

网页坐标按交接。左右开口 1×7，顶 4×1、底 4×2，按场景 Portal 触发区沿边长度和保护层厚度投影。对象按 Transform 层级及 Box/PolygonCollider2D 坐标投影，斜面 points 为框内归一化 [u,v] 列表。渡舟和蒲公英同一 GameObject 多碰撞合为一个框，parts 为 [{id,x,y,w,h}]，相对父框归一化，随父框缩放移动。sourceName、gameObject、source 等为原场景来源信息，source.recovery 与 port.spawn 是原始局部坐标参考，修改后不自动重算。默认出生用 0.8 方框中心。保护墙锁定。无通用 YAML 支持，针对当前序列化格式。

runtime 为手工映射机制和提示标记，来自 WindpathCanopy、WindpathSummit 及 Ridge、Crest 分部和场景位置，包括 F8/F9 补翼环、F9/S8 叶轮、S4/6/8 环、S7/8 风场及刺、S8 喷口和 S10 峰旗判定与出口。叶轮和提示采用示意尺寸，风场/刺优先采用可见区域，未复现角色触发条件。新版本代码或场景变动需重新人工核对这些常量。未导入所有装饰、背景、文本、动态提示或模拟机关逻辑、运动轨迹及激活条件。无 Unity 回写或可通关结论。
