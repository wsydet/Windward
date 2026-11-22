# 九图问题修复回执 · 2026-11-15

状态：**推荐修改、约定局部复测、短段采样与现场清理已完成；切镜加载长帧已取得归因证据，尚未消除。** 最终结果见[局部复测与清理回执](final/README.md)。用户在同一对话明确授权“可以，按照你的推荐来”，并确认处理原生弹窗后继续。本回执承接[九图方案](../../design/planning/screenshot-issues-20261115/README.md)，不扩大为全图/构建性能验收。

## 已保存的修改

|截图编号|实际修改|已取得的验证 / 尚未完成|
|---|---|---|
|1|新增产品统一显示策略：默认 VSync；关闭后可选 60 / 120 / 144。接入现有设置页和 PlayerPrefs，切镜不反复改设置|实际设置按钮切换三档和 VSync，API 值及按钮禁用状态正确。已完成约定短段与 CPU Profiler 采样；仍有场景/Tilemap 启用长帧，不能宣称尖峰已消除|
|2|停用 PrologueA 的 RetainedPhysics_0 / 1 / 4 三块旧孤立碰撞|Unity 保存及离线复核均为 inactive；左侧已签收的透明安全墙保留。运行中旧区域盒扫无命中，A→B 实走通过；不冒称自然跳到了全部旧碎片高度|
|3、5|墙滑时以当前间距计算本步有限水平贴靠速度，由物理解算建立接触；保留碰撞体和原滑落速度|左右方向两项真实物理模拟通过：收敛到小于 0.025 世界单位，未穿墙。没有全局移动角色 Sprite；补录了实际墙滑帧并检查不透明边与碰撞边对齐；不代签全部动画帧|
|4|将 PrologueC 左入口 x62～65 的四列踏面从 -5 补到 -4，与 B 末列齐平；同步移动该处草/装饰、检查点与到达/默认坐标|已保存并核对地形、检查点稳定 ID。B↔C 累计四次实际跨房通过，包含全新启动先落地后的第一次回程；未改变整房位移或图连接|
|6|FirstStep 默认起点回左点 (-25,-12.59)，同步两份独立试玩配置；定向清除 ForestHost 坑洞背后 56 格旧黑遮挡；荆棘向空腔上移一格，六个危险区改用 20 条可见轮廓路径|真实输入落地、碰刺死亡并恢复到左点，恢复后满血且有地面支撑；截图确认水平黑条消失。右检查点及正式已取得进度语义保留。未扩大下方整行坠落死亡区|
|7～9 空气墙|真实运行定位到 BrokenRoad 主 CompositeCollider。主地形中的 12 个“小花”切片只有约 2～5% 不透明，其余透明区仍占整格实体。已将三组各四格移到 SurfaceDetails 无碰撞装饰层，并清除主显示/实体中的对应格|修复前已采到 D 行走在 x13.984973 停住、接触主地形而非门禁的证据。修复后主显示/实体各 290 格、细节层 12 格且无 Collider；三组已完成实际行走/落地，左右墙为空；森林接口往返也已补测|
|8、9 单向平台|五块补路踏板的 15 段原生木板恢复 y 比例 1，局部 y=-0.4，图片顶仍对齐原承载面；单向平台从墙动作检测中排除|15 段存盘核对及运行截图；平台边缘左右接触、向上穿透、落地、下穿恢复均通过针对性测试。现有五板的位置、宽度及承载高度保留|

BrokenRoad 去掉上层小花的实体格后，同步将上层默认/检查点恢复点最终修正为 (18.5,4.41)（单降高度后仍贴入左侧实体，续验已补正），避免继续站在原来的透明格上；检查点 ID、触发区及其他检查点保留。

## 代码与 UI

- EntitySensors2D：单向体不提供墙动作资格；新增按间距求贴靠速度的方法。PlayerWallMotion 的滑墙分支使用该速度。
- WindwardFramePacing / WindwardFlowModule：统一应用产品显示设置。没有修改 QualitySettings 全局资产或固定物理步长。
- EUISettingPage：沿用现有正式 Prefab，追加业务 Extension 根绑定，通过用户 partial 接线；原框架绑定和生成绑定代码保持。实际 UI 见下图。
- WindwardPassabilityProbe：为明确标记的 authoring review 增加显式诊断坐标入口，仍执行实际出生安全校验；诊断证据不记作正式接口通过。测试临时 pacing 增加 VSync 保存/恢复。

![实际设置页截图](settings-overlay.png)

这里是运行时 ScreenCapture 的完整叠加 UI；`settings-after.png` 是相机回退截图，不包含 Overlay UI，不能拿它证明面板布局。`brokenroad-after.png` 是木板修复后、12 小花格修复前的运行画面，也不能当作最终空气墙消失的证据。

## 实际验证

1. 三批 C# 均经 Unity MCP 显式 `refresh_unity compile=request`，确认本次域重载、新 API / 程序集 MVID 已加载、非 compiling/updating，再读取 Console，均无编译错误。
   - 核心：Entity MVID `8fc5cb29-b65d-4b69-ab33-f59be6040e63`，运行时 `7402ddb0-f8ed-4ce4-b473-afae0d0e7345`，见 [compile-1.json](compile-1.json)。
   - 设置业务 partial：UI MVID `9f2c969d-ae6f-403d-b7f2-8fc8c7ac5b9d`，新方法已加载，绑定验证见 [ui-binding.json](ui-binding.json)。
   - 诊断工具：域重载标记 `1794701145660`，Editor MVID `281e0bd0-1438-4f0b-b1a7-499efeef9ead`，Start 的三参数 API 已加载，Console 无错误/警告。此后没有新增 C# 修改。
2. PlayMode 定向 job `fc96f9e2cf4548ac87c52e0c259f154b`：**10 / 10 通过**，其中 4 个新参数化回归用例、6 个已有直接相关用例；没有运行全程序集。覆盖普通墙跳/墙滑、左右贴靠、单向平台边缘/上穿/落地/下穿恢复，以及透明安全墙拒绝墙技。详见 [tests.json](tests.json)。
3. FirstStep 使用现有正式 Adjacent_Ready 试玩配置、独立进度根。初次落地约 (-25,-12.60998)，碰刺死亡后 CompletedRecoveries=1、回同一左点、Health=100、Ground=true。见 [接触](firststep-contact.json)、[恢复](firststep-recovery.json)和[输入原件](../evidence/passability-20261107/screenshot-issues-20261115/firststep/)。未读写正式存档。
4. 现有设置页实际按钮验证：关闭同步为 120；切换 144→60→120；重新开启为 vSync=1、target=-1、上限按钮禁用。测试结束前设回 VSync 开/120。见 [settings-interaction.json](settings-interaction.json)。
5. BrokenRoad 正式相邻关预检因既有 JumpMushroom 及 Bottom/Right 接口条件拒绝；没有修改暂缓邻关。改用明确标记的效果查看诊断，实际接触证明三组花格中第一组的阻挡源，跳过它可继续前进。见 [运行接触](brokenroad-low-obstruction.json)、[花格透明像素](brokenroad-flower-cause.json)、[最终格移动清单](brokenroad-details-adopted.json)、[存盘 Tilemap](brokenroad-saved-tilemaps.json)。这不签收 JumpMushroom 或整条 F 路线。
6. 离线一致性：四个房间的检查点/危险区稳定身份未变；仅四房本地 JSON 改动，其余 29 份 Room 基线不变（包括非正式第 33 房）；12 花格只有装饰归属；六区 20 条危险路径；15 木板显示均有记录。见 [static-consistency.json](static-consistency.json)。PrologueA / FirstStep 主 Tilemap 随 Unity 保存重排了 Sprite 缓存索引；解析索引引用后全部格内容相同，没有额外改变地形，见 [sprite-index-reserialization.json](sprite-index-reserialization.json)。完整序列化差异字段见 [serialized-delta.json](serialized-delta.json)。这些是存盘/来源检查，不是运行证明。
7. Git whitespace 检查：C# 没有新增空白错误。Unity 序列化资产的空字段行有常见尾空格，未为格式清理手改 YAML。首次全目录 diff 检查的 Git LFS helper 遇到 MSYS 沙箱错误，随后对实际业务源/Unity 资产使用禁用该 filter 的只读检查，未改变 Git/LFS 配置。

## MCP 中断与接续结果

首次连接故障按规范重试 10 次后暂停；恢复后补测 B/C，BrokenRoad 启动又被原生确认流程阻塞。原始状态和待办保留在 [恢复后历史记录](resumed/README.md)，首次断连清单见 [mcp-recovery.json](mcp-recovery.json)。这些已经不是当前阻塞。

用户处理弹窗后重新核对原启动结果，确认原会话已结束才开始新的局部诊断。现已完成三组花格、单向平台侧擦、A 旧残片实际碰撞查询和 A→B、全新 C 首次落地回程、森林接口往返、约定短段帧耗时及 CPU Profiler 采样。所有临时配置/输入/采样和试玩均已清理，最终 FrameworkScene 编辑模式、场景干净，Console 零错误/警告。见[最终回执](final/README.md)。

性能限制明确保留：主循环采到约 71ms 场景激活帧，其中 Tilemap 启用约 43ms；编辑器 MCP/SceneView 开销另行区分。限帧不能消除该开销，本轮没有改变固定一跳驻留、重写缓存或对全图做资源烘焙，也没有构建性能验收。

## 本地源同步、临时清理及回退

> 2026-11-23：本批 28 份修改前备份与 2 份 observed-transient 原件已纳入[历史快照归档](../history-backups-20261123/README.md)。新检出可按其中说明取得 LFS 归档、隔离解压并核对逐项 SHA，再参考本回执定向恢复；本地展开原件保留。下文“本轮”仍指 2026-11-15 的历史执行。

本地妙搭采用基线已同步四房保存后的显示几何、荆棘/检查点数据和来源 SHA；追加 12 花格的无碰撞细节层及 15 原生木板的显示。没有调用退役迁移驱动，没有线上发布。同步脚本[入口](sync-local-baseline.py)从本轮只读备份重建，复用旧脚本的纯 UV 数学函数，未执行旧迁移入口；本轮完整快照已另存，BrokenRoad 最终花格依据保存后的格清单和实际序列化新层 ID 合成。基线明确标记未完成的运行验收，不以 SHA 同步替代通过证据。

修改前原字节、SHA 见 [backup-manifest.json](backup-manifest.json)、[all-backups.json](all-backups.json)及 backup。后续补充的机制/危险区 JSON 也保存原字节。临时放宽的 BrokenRoad review Trial.asset 及试玩产生的 TMP 动态字形缓存已定向恢复原字节，观察版本另存在 observed-transient，见 [transient-cleanup.json](transient-cleanup.json)；后续已经通过 MCP 核对其导入值及全部试玩/虚拟输入释放，见 final 下的还原和现场证据。

回退须依据具体文件及本轮差异定向恢复，保护后续编辑，不能整目录覆盖或 Git reset。一次性 Unity 修改脚本仅作执行证据，**不能重复运行**：入口补高、荆棘位移和平台偏移不是幂等操作。

本轮未改 PackageCache / 模板 / 框架仓库，未升级、部署模板，未构建、提交、推送或发布。Entity/Player 两项复用行为仅记为后续模板回流候选。本回执不重开已收束的编辑器低帧率、三章后处理专题，不扩展到 Flying/Travel 或正式起点至结局闭环。
