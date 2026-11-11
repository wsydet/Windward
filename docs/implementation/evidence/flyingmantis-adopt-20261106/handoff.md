# FlyingMantis 正式采用与网页发布（2026-11-06）

用户已批准左侧标准入口候选写入Unity并同步网页，现已保存、回读和发布完成。

## 正式结果

- 场景：`Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Forest/FlyingMantis_Content.unity`。
- roomId `wwr-forest-11dbc64b059c3201`、场景GUID `458f95ef41b24a209223bc721ad15f38` 保持。
- 沿已确认画面采用房框 `[139,79.5,42,24]`，原框为 `[139,77,42,24]`；相机按单屏顶对齐配置。未整体平移内容。
- 405格主体与持久Grid碰撞一致，Composite保存重开通过；补回旧版25格、左口去9补21，保留螳螂下层通关路线。
- 78格荆棘恢复旧项目0.6×0.6网格间距，仍引用原Tile和原格坐标；5个伤害盒、伤害脚本及Transform逐字段保持，排序在主体后方。
- 原2段单向平台Box/Effector位置与踏面90.5保持；8个原生机关的对象/组件身份、行为JSON、引用、位置、碰撞全部一致。
- 原隐藏墙40格视觉恢复前遮挡排序450，与候选一致；原触发消隐脚本及引用不变。
- 左口净高7格、内侧4格深净空，踏面95.5，触发中心(139,99)。保留默认/检查点恢复字段。
- 原木、特殊转角与局部补片按候选保留；网页手动特殊片不会被错误加入森林自动图库。

## 验证与同步

- [保存重开校验](reopened-integrity.json)：405实体、Composite正常、缺组件0、相机边界一致。
- [身份与画面校验](identity-visual-check.json)：8机关、5伤害对象保持；Unity真实顶点/UV渲染与确认候选逐像素零差异。
- [保护与网页校验](protected-and-web-check.json)：1385份保护文件，仅本关Scene/Room和网页3数据文件发生预期变化；其余11关、134机关及其他危险目录不变。网页物化画面与Unity逐像素零差异。
- [网页数据检查](web-check.json)：1467项、1062视觉项、8机关、2平台、78荆棘；无未消费的机关移动/创建指令。
- Unity MCP资源刷新完成回到idle，Console error 0；本轮未改C#/asmdef，未进入Play或运行全量/长测试。
- Unity JSON `Assets/Game/Development/Windward/AdoptedArt20261105/UnityProgress.json`；映射 `FlyingMantisResourceMapping.json`。
- 新网页基准 `unity-29b34309ae1382a0dc9f`，累计12关；冻结rooms.json未重导出。
- 网页提交 `f98f66a9552268ef5262a6b234e62602c783d614` 已推送 `origin/sprint/default`，precommit和Vite生产构建通过；发布 `7704958913957694712` finished且commit一致、error_logs空。
- [线上导出核对](published-check.json)确认本关采用基准、画面和机关引用。线上入口 https://h5x3dy9zwd.feishu.link/app/app_17hb7jtcyk3 ，原公开范围保持。未提交/推送Unity主仓库，未删旧素材/缓存/草稿。

## 尚未通过的事项

- 左口(139,99)与StickerBehind右口(138.5,97)仍有0.5/2格差，未移动邻关或Graph。
- 右口Right/0原触发(181,96.5)、顶口Top/3原触发(168,101)保持身份与位置；实际物理门洞和新版房框仍待局部配对，不把old-physical审阅标记作为正式ID。
- 本关是已采用美术与原玩法几何恢复，不代表所有接缝兼容；螳螂路线、破碎恢复、触发伤害和跨关通行未实机验收。
- 全部关卡换图并完成全引用核对前，不删除旧素材。

## 回退与接续

原Scene/Room与网页数据备份在 `.utmp/flyingmantis-adopt-20261106/before*`；正式记录以placement-saved、after-native及上述回执为准。独立预检及正式保存均出现工具超时，已等待原回执完成，没有重复执行。后续从本状态继续，不重跑旧expectedSceneSha的采用脚本。
