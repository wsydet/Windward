# BounceOtherWay 第四版采用接续（2026-11-06）

用户已授权 v4 正式写入 Unity、碰撞对齐、引用核对及同步发布现有网页。

## 已完成

- 正式 Scene/Room 已保存；单次排队回调经确认仍在队列中后摘除并执行原回调一次，没有重复提交保存。
- 保存重开检查通过：455 个主体实体格，1833 项图形/碰撞定位无偏差，2 格单向平台的碰撞踏面和 PlatformEffector2D 属性保持。
- 两团 23 格荆棘按真实不透明像素合并为 104/115 条矩形路径，绑定原两个地面伤害对象。其余 4 个不对应可见荆棘的旧伤害对象停用并保留身份和参数。6 个对象不删除。
- 5 个原机关（2 个方向蘑菇、破碎平台、隐藏墙、检查点）身份、行为参数、关联引用、碰撞和世界位置均与采用前相同。
- 保存数据渲染 unity-saved.png 与用户确认 v4 候选逐像素一致。1385 个保护文件中仅目标 Scene/Room 及网页 3 个数据文件变化，其余1380个不变；原贴图、其他场景、冻结 rooms.json 保留。
- 网页 materialize 检查：1838 项，1383 个显示项，5机关、2平台、23荆棘；未消耗移动/创建指令均0；几何错误0；原9个已采用关卡行内容不变。
- UnityProgress.json 已通过 MCP 刷新并读取确认 snapshot=unity-22158f7070e9722e4c2f；FrameworkScene 干净，Console error=0。本轮未修改C#/asmdef，无需代码编译。
- 前端生产构建通过，只有已有的包类型/大bundle警告。

## 发布完成及线上核对

- 嵌套网页仓库提交 `34e94aed75ee70226e4d4df53deee482ab6cbd41` 已推送 `origin/sprint/default`；正常 pre-commit lint 通过。Unity主仓库没有提交或推送。
- Release `7704916441590647994` 已 `finished`，返回commit与本轮一致，error_logs为空。
- 地址：https://h5x3dy9zwd.feishu.link/app/app_17hb7jtcyk3#wwr-forest-2df1548254742f3d
- 在线页面显示本关新版地图、两只方向蘑菇、破碎平台（网页名“消失平台”）、隐藏墙（原空视觉）及检查点；浏览器错误0。
- 从线上页面实际导出的草稿标记 `unity-22158f7070e9722e4c2f`。本关patch、5机关全部引用与参数、23荆棘项与本地保存基准完全一致；2接口位置一致，仅网页补充其规范版本字段；无未消耗移动/创建指令。
- 在线核对：`online-check.json`、`online-room-export.json`、`web-published-full.jpg`；保存画面：`unity-saved.png`。
- 原有飞书 `windward-miaoda` 授权可用，无需扫码。没有升级CLI/框架或改变应用访问范围。
- 自动审批曾拒绝刷新一个显示布局修改的核对页，担心丢失状态；遵循其建议改用新标签页完成检查，没有刷新、清理或覆盖既有草稿。

## 明确保留待办

邻关 Left/2、Top/0 的世界接缝及完整弹射路线未运行Play验收；本轮不重排Graph或邻关。保存重开、渲染和几何检查不代替运行玩法验收。

## 历史失败说明

last-error.txt / preview-first-failure-history.txt 为首次预检 Unity fake-null 的历史失败；改用显式 null 比较后第二次预检通过。首次重开验证只在报告序列化 Vector2 时失败，改写数组后完成检查。均非现有保存结果的失败状态。
