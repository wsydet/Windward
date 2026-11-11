# 老项目静态参考归档（2026-11-09）

当前33房已建立完整对应目录：`Assets/Game/Development/Windward/OriginalRoomReferences20261109/`，打开其中 `index.html` 按房间浏览，Unity Project 窗口可按房名搜索。

32个老房各保留 Original、Raw、Full 三种原图；当前新增的 FallingMantisApproach 在老项目没有原房，第33项明确标为 ContextOnly，仅提供旧森林区域全图参考。共97张 PNG，不能将第33项认作原设计截图。

这些图片来自已有 Mountain 静态图集，是根据旧场景序列化数据复原的参考图，并非旧项目运行截图；不表达动画、载具运动或可通关性。来源缺口与呈现范围保存在 source-handoff.md。reference-index.json 保存当前 roomId 与老 sourceId 的对应、图像来源及 SHA256。

全部复制文件与来源哈希一致；Unity 已导入97张，Point 过滤。证据：original-reference-import-20261109.json、original-reference-unity-import-20261109.json。没有将参考图挂进运行场景，也没有为此次归档改地形或设计 JSON。

## 同期试玩接续状态

Travel 用户确认方案已落盘：删除隐藏墙；X190.5–192.5 两列突起各向下延长2格；中央台体、荆棘和伤害区一起左移3格；蘑菇中心移至X190，底部长条陷阱不动。Ember规则瓦片平移恢复问题已通过实际格坐标迁移修正，另建两个半格锚点瓦片，未改共享原瓦片。对比图为 travel-redesign-20261109-before.png、travel-redesign-20261109-after.png。

三房独立预检已完成；尚未完成三房运行复测。隔离 Trial 关闭邻房，不代表正式跨房连通性通过。Travel r237 原生载具登乘成功；r238 后续路线实际死亡，不能记为通关。此后已用中性输入完成自然死亡恢复，当前 Play23 保持暂停，Travel 右侧检查点 (210.5,142.389969)，生命100，非死亡/复活中，恢复计数2。captureFramerate 已恢复0。独立存储 e0320e143583472dbd879a002905e96f，未恢复旧档、未重复启动；原完成轮次保持独立。

接续：Travel 新回程的完整路线、序章 C 长缺口、FlyingMantis 上层仍需真实按键复测。JumpMushroom 留给用户自行测试，不计作本轮通过。
