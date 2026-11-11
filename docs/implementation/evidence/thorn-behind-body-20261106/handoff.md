# 已采用关卡荆棘统一后置（2026-11-06）

用户要求前面完成关卡中的荆棘统一叠在主体后面。已完成 Unity 保存重开、网页同步与发布。

## 本轮范围与统一规则

12个已采用关卡中7关含荆棘，共379格、8个Tilemap；其中6关的207格需要修正，172格原本已后置。统一使用 WW_Terrain / sortingOrder=-1，位于背景上、主体0下。网页危险层order=-1，7关新建荆棘默认排序检查通过。后续关卡适配沿用本规则，不能再把埋入主体的一行设为WorldObjects/110或TerrainDecor；碰撞和伤害范围独立保留，不因遮挡自行裁切。

| 关卡 | 荆棘格数 | 本轮 |
|---|---:|---|
| FirstStep 森林入口 | 20 | 全部后置 |
| JumpMushroom 蘑菇教学 | 32 | 全部后置 |
| MushroomForest 蘑菇森林 | 82 | 全部后置 |
| StandOnMantis 螳螂承载 | 34 | 全部后置 |
| BounceOtherWay 反向弹射 | 23 | 全部后置 |
| StickerBehind 背后的贴纸 | 110 | 新增16格后置，原94格保持 |
| FlyingMantis 飞行螳螂 | 78 | 原本正确，只复核 |

## 验证证据

- [Unity回读](unity-validation.json)：7场景重开，逐组件比较，仅6个TilemapRenderer排序字段改变。RuleTile重开产生的临时Sprite缓存槽索引按实际UV/顶点验证；Tile引用、格子、矩阵、Grid和所有其他组件字段一致。
- 原荆棘位置/伤害盒与Polygon、触发、单向平台、机关行为和引用全部保持。无代码/asmdef更改；MCP资源刷新完成，Console error0；未Play或全量/长测试。
- [网页检查](web-validation.json)：379格荆棘全部后置，几何/Tile/矩阵/伤害绑定不变，新放置排序-1。
- [像素差异审计](pixel-difference-audit.json)：4关网页与Unity真实顶点渲染完全一致；蘑菇教学、蘑菇森林及螳螂承载仍有原先静态机关图差异，前后差异图完全一致，本轮未引入新差异。
- [保护核对](protection-check.json)：1385文件检查；仅6关Scene和网页4数据文件出现预期变化。其他采用关卡、原素材、Room/Graph及冻结rooms.json不变。
- 备份、脚本 `.utmp/thorn-behind-body-20261106`；每关before/after/comparison PNG保存在本目录。

## 同步发布

UnityProgress及相关ResourceMapping已更新；机关/贴纸目录只更新变更场景SHA，不改变身份/行为。网页基准 `unity-d5545dcfb45da9a1049e`，仍为12关。

网页提交 `5bdb720e26981dbc2c8adc0458b44ea220698b2c`，发布 `7704962501046390018` finished，commit一致，precommit/Vite构建通过。入口 https://h5x3dy9zwd.feishu.link/app/app_17hb7jtcyk3 ，权限保持。线上已加载本次提交的程序；页面仍停在“正在读取Unity副本”，尚未完成线上地图显示与导出回读。发布成功不等同于此项验证通过，待资源加载恢复后继续核对。 [线上核对状态](published-check.json)。无Unity主仓库提交推送，无旧素材/草稿/缓存删除。

既有接口配对、整条路线验收仍是原待办，本轮没有修改关卡布局。
