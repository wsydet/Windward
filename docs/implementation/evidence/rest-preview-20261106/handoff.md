> **已出r2修正候选**：用户授权后，Top/3实际通道和邻关底口局部已重做；继续工作请使用[r2接续](../rest-top-exit-r2-20261106/handoff.md)。本页r1保留为历史。

> **最新纠偏：上方实体出口偏离登记 Top/3 槽位5格，且仍为旧6格宽；r1不能作为整关接口已完成版本采用。** 见 [出口位置复核](exit-position-audit.md) / [标注图](exit-position-audit.png)。本轮只标注问题，未改候选几何。

# 休息处 r1：原版适配与蒲公英接力顶口配对（本地待确认）

2026-11-06 用户授权：确认蒲公英接力左侧绿色接缝本地归档，继续休息处，并与蒲公英接力右上出口一起制作预览；不写入 Unity / 网页。

## 审阅入口

- [老项目原版 / 休息处候选](comparison.png)
- [蒲公英接力右上口 / 休息处左下口局部对照](seam-comparison.png)
- [接口与平台标注](seam-annotated.png)
- [休息处完整候选](candidate-room.png)
- [隐藏墙消隐后示意](hidden-wall-revealed.png)

原版使用 Mountain `forest/572031565` 的真实贴图、切片 UV 和几何，不使用当前已经移动过的 Unity 场景冒充原版。原版与候选保持相同尺度；候选整体移位后使用对应取景。

## 本轮候选

- 休息处目标房框 `[213,103.5,42,24]`，原版审阅框 `[202,93.75,42,24]`；相对 Mountain 统一位移 `(+11,+9.75)`。原始关内地形、中央树干、旗帜、检查点、隐藏空间、上方平台及原来的上行路线保持。
- 休息处 Bottom/0 与蒲公英接力 Top/4 同锚点 `(218,103.5)`，实物通道为 x216—220 共4格，入口绿色侧壁延伸连续。
- 原入口横跨4格的平台，候选保留右侧 x218—220 两格（踏面 y105.5），左侧 x216—218 留两格回落空间。仅删候选中的左两格平台，右端原支撑保留；从平台到右边原草地仍为1格台阶。平台物理正式写入时须同步采用同样的2格范围。
- 新图集替换主体和可匹配背景，内部安静黑填充，外围补84格黑色主体及对应碰撞。Ground 中16片原枯木装饰单独分层，保持玩家下方，不增加碰撞。
- 中央树干实际来自老场景公共 `tree/tree1` 图层，纳入本房框内候选，排序在远背景之后；未误删或当作地形。右侧88格隐藏墙与原隐藏空间保持，内部接壤处不再画显眼封闭方框；真实触发消隐参数保持原记录。
- 蒲公英接力使用已经确认的 r2 数据，整份候选没有变化；左侧及飞行螳螂联动文件哈希与确认记录完全一致。新配对的改动在休息处一侧。

## 校验及尚未完成项

[checks.json](checks.json)：531个主体矩形与碰撞一一对应，无重复重叠；4格接缝及2格回落缝静态无主体阻塞，7处宽1格、高1.75格身体样本无主体穿插。88片隐藏墙范围、原 Sprite 对象保持；当前2条机关身份、组件和行为摘要另存 [preserved-current-identities.json](preserved-current-identities.json)。1385份正式场景/资源/网页数据保护哈希未变。

这是静态预览校验，没有进入 Play，不能替代实际跳跃与切房验收。休息处顶口与 Crossroad 的配对留给下一关：保留老场景实际6格宽上行空间，本轮没有按当前 Top/3 锚点强行封堵、移动该路线，也未声称顶口已完成4格规范化。

29形不覆盖的8处背景组合保留原片；组装树干/根系等细节也保留原像素，未硬套近似瓦片。剩余原图明细与公共树干分片共213条见 [remaining-original-detail-references.json](remaining-original-detail-references.json)，这不是213件独立物件。集中采用前需补完整对象或子区域的新图集引用映射，不能宣称本候选已经零旧素材引用。主体候选不因这项引用整理而改变美术。

## 后续执行入口

候选布局和接口：[candidate-plan.json](candidate-plan.json)；原坐标候选：[candidate-framed-native.json](candidate-framed-native.json)；目标世界坐标：[candidate-target-world.json](candidate-target-world.json)；配对蒲公英：[DandelionBounce-paired-native.json](DandelionBounce-paired-native.json)。逐格映射见 candidate-mapping.json，局部变化见 geometry-changes.json，来源及保护摘要见 source-audit.json / protected-before.json。生成脚本归档在本目录 scripts/。

当前状态：**休息处及顶口配对候选待用户确认**。确认也只加入本地批量队列；等待统一采用授权，不保存正式 Unity、不更新冻结 rooms.json、不发布网页。左侧 r2 已确认状态见 [左侧批准回执](../dandelionbounce-left-seam-preview-20261106/approval.json)。
