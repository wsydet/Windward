# StickerBehind 第二版采用（2026-11-06）

用户已授权正式写入、同步并发布网页。当前阶段：Unity 已保存、资源JSON已同步，网页已发布并完成线上显示及导出回读核对。

- 源候选：`../stickerbehind-preview-v2-20261106/candidate-resolved.json`。
- 单向平台两段连同碰撞下移3格；两凹槽各4×2荆棘，露出1格，嵌入1格，地板不下降。
- 复用原地面伤害对象430093491，以露出像素轮廓分为两处，保留伤害参数；其他4个原伤害对象不变。
- 保留7个机关、贴纸、原GUID与行为引用；原空隐藏墙维持现状。
- 冻结rooms.json、其他关卡、旧素材不修改；完整Play路线与邻关通行待后续验收。
- 备份与脚本：`.utmp/stickerbehind-adopt-20261106`；正式保存以placement-saved和reopened-integrity回执为准，超时不重复写入。

## 已完成验证

- 正式场景：`Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Forest/StickerBehind_Content.unity`；roomId `wwr-forest-bec59908c3ed3e6f`，GUID 保持 `a19ca4e4434f40e8b66e99887d4e99bf`。
- 房框 `[96.5,84.5,42,24]`；Bottom/0 `[101.5,84.5]`，Right/1 `[138.5,97]`。原玩法对象世界位置保持，两格单向平台按批准下移3格。
- 保存重开：403格持久 Grid 实体瓦片，Composite 生成成功；两格原单向平台 BoxCollider/Effector 同步，踏面85.5；82段不透明像素矩形组成两个凹槽的 Polygon 触发范围，原伤害对象430093491改引该碰撞，旧长Box停用。其他4个伤害对象/范围不变。
- 7个机关（2蘑菇、2破碎平台、1空隐藏墙、2检查点）的 GlobalObjectId、组件身份、行为JSON、引用、位置、碰撞均一致；贴纸 `forest-sticker-6`（对象201457369）的奖励身份、目录引用、呈现参数及2×2触发保留，只更新正式排序。
- 94格原荆棘保持主体后方排序-1；新增16格排序110。原空隐藏墙保持为空，没有新增藏贴纸范围。
- `identity-visual-check.json`：Unity保存后真实Sprite顶点/UV渲染与第二版候选逐像素零差异。`web-unity-diff.png`：网页物化结果与Unity逐像素零差异。
- `reopened-integrity.json`：保存重开通过、缺组件0；经MCP资源刷新回到idle，Console error 0。本轮未修改项目C#/asmdef，因此未触发脚本编译；未进入Play或运行全量测试。
- `protected-and-web-check.json`：核对1385个保护文件，仅本关Scene/Room和4个网页数据文件发生预期变化；其他10关采用记录、135个机关和其他房危险目录保持。原素材及冻结rooms.json不变。
- 网页额外修正：已采用危险Tilemap按Unity图层保留排序和精确伤害对象绑定，贴纸支持已采用排序。2个岩石特殊角手动指定，避免自动规则重新换图。
- 网页数据1603项（含403实体碰撞），1200视觉项；7机关、1贴纸、2单向平台、110荆棘；无未消耗的机关移动/创建命令。

## 同步与发布

- Unity JSON：`Assets/Game/Development/Windward/AdoptedArt20261105/UnityProgress.json`，映射 `StickerBehindResourceMapping.json`。
- 新网页基准 `unity-9396ee38949e96e5c8ac`，累计11关。
- 网页仓库提交 `18f512ecd32f6e93b0a7f95fd816c8bed3702c8c`，已推送 `origin/sprint/default`；生产构建和正常precommit检查通过。没有提交/推送Unity主仓库。
- 发布ID `7704943070467886261` 已finished，commit与本轮一致；线上地址 https://h5x3dy9zwd.feishu.link/app/app_17hb7jtcyk3#wwr-forest-bec59908c3ed3e6f 。

## 待后续验收

- 完整弹射路线、破碎恢复、伤害触发与死亡恢复尚未Play验收；不能把静态保存检查当作玩法通过。
- Bottom/0与上一关Top/0中心一致，完整无缝通行和Right/1邻关接口仍待配对；本轮没有改Graph或邻关。
- 13个原生藤蔓局部切片仍有原资源引用，明确保留以维持像素尺寸；不是“旧资源已经全部可删”。其余特殊图形沿明确映射保留，旧资源清理须等全关迁移及引用审计完成。

## 线上完成回执

- `release-finished.json`：发布finished及对应提交。
- `web-published-full.jpg`：发布后的真实网页画面，打开新标签核对，没有清理或覆盖现有草稿。
- `published-check.json`、`published-export.json`：从线上导出后，确认基准unity-9396ee38949e96e5c8ac、房框/出入口、7机关/1贴纸/110荆棘/2平台引用一致，机关待移动/创建均为0。
- 导出正常补齐403格规则的稳定种子/规则资产等812个派生字段，实际已保存`unityTile`引用不变；比较按真实materialize结果核对，不冒充原始JSON逐字节相同。端口导出按既有约定补Top/Bottom v7、侧口v6（侧口几何等价）。
- 页面Console error 0。生产构建及正常precommit检查通过；网页仓库工作区干净。
- 本关Scene最终SHA256：`267de20d5d2a524a7452d8d8afa6e072afd7790b1f13442abe86916b8dbd31e9`。
