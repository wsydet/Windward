# 山顶逐关网页审阅

十关已确认并写回。第二关原点 Y 校正为 −7.25，第二、五关的五处装饰调整存储格并保留绘制位置。九组连接中心已对齐。写回前场景可从 e5983cc9 恢复，before-unity 已归档至项目同级 Windward-Archives/review-20261214 下的原相对路径，历史合稿和各关草稿仅用于回溯。

[正式网页](https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3#wwr-summit-395565921bbd0ba2) · [Unity 实际截图](unity.png) · [机关回读](unity-readback.json)

正式基准 unity-layers-efc5f0c799ffb5d6ed7e。妙搭 sprint/default 提交 30d7051d1927970e1cfbf6c7a6084e341f590dd7，发布 7718956901753293848 已完成。十间均为 42×24，第一关左侧使用可变双槽，第二关两边中槽，第十关左下槽。Unity 重开验证了9,378 格地块资源及矩阵、158 个实体碰撞盒、相机中心、单向平台、端口锚点、检查点和图连接。十个空隐藏墙占位已停用，未删除源身份。编辑器旧安全墙同步工具缺少模板所有权记录，本次使用现有墙组件配置并逐格核对开口。未运行 Play 角色通行、云换乘、坠落重生和终点测试。

正式基准为 [unity-baseline.json](../../Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/unity-baseline.json)。以下逐关记录是写回前的历史状态。

## 历史逐关记录

### 01 随云移动 · 已确认

[妙搭草稿](https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3/?draft=774b996b-4a35-47a3-b389-fb8134881b4d#wwr-summit-395565921bbd0ba2) · [回读截图](01-MoveWithCloud.png) · [网页导入文件](01-MoveWithCloud.json)

保留单间，起跳台左移两格、上移一格，两侧延至房底。谷底补齐 60 个背景格。可乘坐的白云、检查点与中柱不动。左侧上中双槽，写回时按序章 A 实现可变口，支持只开中槽。右上 Right/0 保持双向。移动云的持续时间及速度保持原值，待实跑核对。

### 02 墙与跳跃 · 已确认

[妙搭草稿](https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3/?draft=6d39214f-3363-46ec-ba17-08e693911a79#wwr-summit-b2effd177463261a) · [回读截图](02-WallAndJump.png) · [网页导入文件](02-WallAndJump.json)

取原第 7 至 30 行（从 0 计），上移 7 格，保留消失平台、检查点、中柱尖刺和旗串，补齐右侧两列及底部实体碰撞。双向 Left/1 和 Right/1 替换原两侧底槽。第一关 Right/0 与本关 Left/1 的中心高度对齐。全部定稿后复核第三关接口及图连接，实跑前不认定通关。

复核备注：中柱旁“隐藏墙（空视觉）”是旧机关 OriginalSecretVisual 的网页参考框。登记的可见部件为零，实体碰撞禁用。当前确认稿保留原记录，尚未写回 Unity。

## 全章空隐藏墙清理

[32 间房核对表](secret-wall-review.json) 记录 4 个已停用、21 个待统一写回时清理、7 个保留。仅过滤无视觉且无有效触发或实体范围的占位机关，保留旧草稿的 ID 校验。网页 release 7718937625923275809，提交 c8099395a35d8cb5ed25ad2b6627d16e2e7ba0aa 已完成。Unity 和正式基准未改。

### 03 从墙到云 · 已确认

[妙搭草稿](https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3/?draft=c80f8a8b-3171-4127-8d3e-2ca3ec1306b5#wwr-summit-99a838857297b1ad) · [回读截图](03-FromWallToCloud.png) · [网页导入文件](03-FromWallToCloud.json)

保留上半间的攀墙、刺台、移动云，采用 Left/2 与 Right/0。右侧落脚台、石头和单向平台下移三格，延伸至房框。检查点移入房内，云海列入背景组。统一写回时检查单向平台碰撞、移动云行程、中央刺台伤害和坠落范围。

### 04 两朵云 · 已确认

[妙搭草稿](https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3/?draft=3c17ab21-6d6f-4eb2-a34e-13d41006669b#wwr-summit-d9dd906c0be05107) · [回读截图](04-TwoCloud.png) · [网页导入文件](04-TwoCloud.json)

保留上半间，主体和两朵云右移五格，右上平路由九格缩到四格。左下入口铺平接 Left/2，右上接 Right/0。检查点移回房内，背景置于云载具之后。统一写回时复核双云移动路径、换乘、背景排序和坠落范围。

### 05 跟随云朵 · 已确认

[妙搭草稿](https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3/?draft=d892778d-246d-424b-a344-728fad667a61#wwr-summit-926e0f0c9931741e) · [老图](../mountain-capture-20261214/27_FollowCloud.png) · [回读截图](05-FollowCloud.png) · [网页导入文件](05-FollowCloud.json)

截取中段，左下接 Left/2，右上接 Right/0。保留侧向蘑菇、移动云、中央刺柱、消失平台，右侧恢复两级落脚台。统一写回时复核云路径、柱底净空、刺柱伤害、平台换乘。右侧崖体内部两格旧边线已替换为内填块。右上台阶补齐内外角，崖脚逐格接齐。

### 06–10 单屏合稿 · 已确认

[妙搭五关草稿](https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3/?draft=89ef125d-075d-4365-8e07-6977c4b07312#wwr-summit-b2b87e53eee85c50) · [左旧右新对照](06-10.png) · [网页导入文件](06-10.json)

| 关卡 | 接口 | 调整 |
| --- | --- | --- |
| 06 JumpToOtherSide | Left/1 → Right/0 | 延伸左崖，云层下移两格，保留双刺柱和消失平台 |
| 07 FollowCloudToOtherSide | Left/1 → Right/0 | 截取上半间，右崖接底，保留云和刺柱 |
| 08 NearTop | Left/2 → Top/4 | 截取上半间，保留阶梯及顶部通道，云边收进山体 |
| 09 VeryClose | Bottom/0 → Right/0 | 裁去越界地形，保留刺坑和入口平台 |
| 10 Top | Left/2 → 终点 | 山体、装饰和峰顶光效下移七格，检查点下移六格，天空对齐房顶 |

05 至 10 的接口中心按草稿世界坐标逐对吻合。统一写回时再测试移动云、消失平台、刺坑、上下转场、复活和终点触发。正式基准与 Unity 未改。
