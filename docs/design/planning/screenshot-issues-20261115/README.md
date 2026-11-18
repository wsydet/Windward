# 九张试玩截图：缺陷排查与修复方案

日期：2026-11-15（Asia/Shanghai）。状态：**用户已授权实施；推荐修复、局部复测与清理完成，代码编译及 10 项定向测试通过；性能加载尖峰有证据但尚未消除**。当前结果见[实施回执](../../../implementation/screenshot-issues-20261115/README.md)。以下正文保留最初调研时点：用户请求为按编号对照九张图“看看这些问题怎么修复”；该调研阶段只读业务源码/资产、对照 Mountain 原工程及原图，使用 Unity MCP 临时 Preview Scene 读取碰撞和显示信息，未修改业务或开始 Play。后续执行以实施回执为准。

## 结论及证据强度

|编号|定位|已确认事实 / 限制|推荐处理|
|---|---|---|---|
|1|帧率策略、切镜负载|PC/Mobile Quality 的 vSyncCount 均为0；当前编辑器 targetFrameRate=-1、vSyncCount=0。未找到产品运行时统一限帧策略。截图600多→100多的切镜尖峰未现场复现，也没有CPU/GPU采样|默认垂直同步；关闭同步时提供60/120/144等明确限帧。另定向采样切镜帧耗时，不能把限帧当性能尖峰已经修复|
|2|PrologueA 右上残片|Preview 中 `__V6LocalMouths/RetainedPhysics_0/1/4` 活跃、无Renderer；相同位置的 RetainedVisual_5～12 全部 inactive。与图中空中阻挡位置吻合；未做真实输入重现|以当前正式地形为准，撤除这三块孤立旧碰撞；同步采用源，检查右出口与邻房，不恢复旧显示碎块来掩盖碰撞|
|3|PrologueB 贴墙视觉|玩家墙探测距离0.06，墙滑设置水平速度0；可以在探测距离内提前进入墙滑并保留间隙。另有Sprite透明边和动画对齐因素；尚未逐帧测量|先区分物理间隙和图片空白。墙滑的接触建立要靠真实接触/受碰撞约束的贴靠；剩余图像误差才做状态限定的Sprite对齐|
|4|PrologueC→PrologueB 回程|独立预览射线：B末列 x61.5 的踏面为-4；C首列 x62.5 的踏面为-5。存在一格实际高差。截图位置与此接缝吻合；不是已证明的运行时门禁故障|成对适配踏面与美术轮廓，形成可双向返回的过渡；同时核对受影响的检查点、到达点和头顶净空，不只隐藏其中一侧|
|5|PrologueC 贴墙视觉|与3共用玩家Prefab、检测与动画路径；可能叠加地形边缘本身的装饰留白|与3一次修复，左右朝向和站立顶墙一起检查|
|6|FirstStep 起点、黑条、荆棘|默认出生点明确写在右侧(7.75,-8.59)；左检查点(-25,-12.59)和右检查点均存在。ForestHost 的旧共享背景图层在坑洞背后保留纯黑瓦片。荆棘图层和危险触发盒独立|默认起点及首次恢复基线回到左检查点；定向裁除旧宿主遮挡、保持新背景连续；荆棘朝可活动空腔外露一格，图像和伤害区一起对齐|
|7|BrokenRoad 下层起步区域|本房没有发现像A房那样的活跃 RetainedPhysics 残片；主碰撞层与主显示层占格均为302、集合一致，显示格无缺失Sprite。不能凭静态图确定实际阻挡者|实际重现时读取 ContactWall/SolidWall/Ground 的碰撞体及所属场景，核对主地形轮廓、塌落平台、邻房和运行时门禁，按命中对象修复|
|8|BrokenRoad 单向踏板、侧面墙技、阻挡|五块 FRouteStep 是后补路线，老图没有；15段 OriginalBoard 的 lossyScale.y=0.2，把原生10×10木板切片压扁。墙面检测未明确排除单向平台；存在“已有任一真实接触即可通过 Detectable，侧向Cast再当墙”的漏洞|恢复原木板的像素比例并保持现有踏面高度；单向平台不参加墙滑/墙跳的动作资格。侧面实体阻挡另按真实接触法线处理；空气墙部分同7定位|
|9|同一 BrokenRoad 的上层/左侧|与8共用平台和玩家检测；截图没有准确世界坐标和碰撞对象名，不能确认每处阻挡均来自平台|与7/8在同一短流程里逐点采证，不能用“主图占格一致”代签运行正确|

图1、2对应PrologueA；3对应PrologueB；4、5对应PrologueC；6对应FirstStep；7～9对应BrokenRoad。关卡匹配依据为路牌、地形、塌落平台及贴纸，与 `Assets/Game/References/Windward/MountainRooms/*_Original.png` 对照。原参考图为源场景静态重建，不是本轮运行截图。截图未携带构建哈希，本结论针对当前工作区，不能宣称已复现截图包的每项行为。

## 已确认问题的细节

### A. 右上孤立碰撞与回程一格台阶

PrologueA 残片的源世界范围：

|对象|中心|尺寸|范围|
|---|---|---|---|
|RetainedPhysics_0|(17.5,-4.4375)|1×0.875|x17～18，y-4.875～-4|
|RetainedPhysics_1|(17.375,-3.9375)|0.75×0.125|x17～17.75，y-4～-3.875|
|RetainedPhysics_4|(17.375,-3.375)|0.75×1|x17～17.75，y-3.875～-2.875|

这些来自历史接口裁片，不是11月11日采用的左侧透明安全墙。A房左安全墙为x[-22,-21]、18格高，应保留。旧 `__RoomProtection` 多个段当前 inactive，也不能整根重新启用或批量删除。

实施先快照这三块及依赖；使用现有制作入口/Undo进行定向撤除，保持原场景GUID、RoomId、端口和合法主体地形。同步当前设计基准中的相关碎块归属，防止后续采用恢复残留。不要运行退役迁移生成器重建整关。

B/C当前蓝图求解Delta均为(0,0)，上述接缝高差不是运行时重复平移。成对改动必须明确最终踏面、过渡范围和生效的主体格，修复后实际走B→C及C→B；若过渡涉及C的检查点落脚面，应调整坐标且保持CheckpointId。不能只加一块高台，把同样的一格门槛移进房内。

### B. 墙滑提前停靠及单向平台动作资格

源码依据：

- `Assets/Game/Module/Entity/EntitySensors2D.cs`：`_wallDistance=0.06`；`SampleWall`用侧向Cast选中；`Detectable`对单向平台只要求 `_shape.IsTouching(collider)`，不要求它的真实接触法线是侧壁。
- `Assets/Game/Module/Player/PlayerContext.cs`：`CanContinueWallSlide`接受ContactWall、向墙输入及下降等条件，不要求真实侧接触。
- `Assets/Game/Module/Player/PlayerWallMotion.cs`：滑墙时水平速度直接置0，可能保留进入检测范围时的距离。
- `Assets/Game/Module/Entity/EntityWallSurface2D.cs`：已有独立动作资格策略，默认允许；安全墙已经使用拒绝策略。
- `Assets/Game/Module/Entity/EntityLedgeProbe2D.cs`：已经明确排除单向体，可参考同一Effector解析条件。
- `Assets/GameResource/Player/Windward/WindwardPlayer.prefab`：碰撞盒1×1.75、墙检测0.06；Sprite本地偏移(-0.4,0.425)。不能全局把角色往墙移一个像素。
- `ProjectSettings/Physics2DSettings.asset`：DefaultContactOffset=0.01，不推荐为本次视觉问题全局改成0。
- Mountain `Assets/Script/PlayerControl.cs`：旧实现墙相关接触走Wall标签分支，平台另有Platform分支。当前实现不能把“任何平台接触”升级为墙动作。

推荐先补明确的单向平台动作排除，保留普通墙和透明安全墙各自语义。实体侧阻挡的SolidWall需要按物理接触/单向规则判定，不能为了不滑墙就关闭整个平台Collider、Ground检测或下落落脚功能。

贴墙间隙需在1倍像素尺度记录：物理边界距离、Sprite最近不透明像素边、地形装饰边以及动画帧。地形PPU=10时一美术像素为0.1世界单位；0.06检测距离本身就有约0.6美术像素，不能称为一整格地形。墙滑应建立真实贴靠，再决定是否需要仅在对应状态启用小幅视觉校准。不要扩大玩家盒、缩小所有检测范围、改跳跃公式或瞬移穿入墙中。

### C. FirstStep 左起点、黑条和荆棘

`Assets/Game/Levels/Windward/Forest/FirstStep.asset` 当前 `_defaultSpawn=(7.75,-8.59)`。内容左检查点为 `forest/6271823672192556911/6271823670815076622/checkpoint-9025530827235013759`，恢复坐标(-25,-12.59)；右点为 `forest/1057989052/checkpoint-9025530827235013759`，坐标(7.75,-8.59)。

默认起点建议改为左点，并核查所有引用它的默认试玩Level/PlayerConfig、章入口和新会话初始基线。不能只移动触发区，因为 `WindwardCheckpoint.Build`使用序列化的 `_recoveryPosition`，不使用触发器中心。`WindwardLife.ActivateCheckpoint`也会在进入其他检查点后更新恢复基线；右点正常走到后是否激活应保持现有检查点语义，不能把正式Continue中已取得的右侧进度强改成左点。本轮没有读取或更改正式存档。

黑条来源是 `ForestHost.unity` 中活跃的共享 `forest/tilemap-418277291/Tiles`，位置(0,-0.25)，Default排序层、Order0。源格y=-14/-13、x=-27～0各28格使用 `SourceTile-207` / `forest2_0`。其纹理为 `Assets/GameResource/Windward/Art/Mechanisms/Secret/forest2.png`，切片rect=(10,80,10,10)，逐像素检查RGB全0、Alpha全255，即完全不透明的黑色。另有y=-12/-11左侧8格，本次不能默认全删。该旧全章层未跟随当前独立房间坑洞重构，位置与图6的水平黑条吻合。

建议按FirstStep可见坑洞范围局部裁除这层过时黑遮挡，或改为当前房间拥有的遮挡；不能关闭整张共享层，否则其他房间的原遮挡和秘密通道会受影响，也不能删除源 `forest2_0` 共享切片。背景Profile、已签收后处理参数继续保持。

荆棘源为独立 `tilemap-4591252622724466816`（ci切片），Trigger则是原danger对象及Web_ThornRegion盒。用户明确要求向外拓展一格：应向玩家可进入的空腔增补/重排可见尖刺，并同步危险轮廓；视觉排序和实际外露高度分别核对。不要只提高SortingOrder却保留埋在土里的尖刺，也不要单独把整片伤害盒扩大一格制造新的隐形伤害。范围覆盖两段坑底及相连端部，保留安全落脚面、入口和平台。

### D. BrokenRoad 五踏板显示

本房的五块 `__FRouteRepair_20261107/FRouteStep_0～4` 是用户此前确认的F路线补路，完整主路已有历史通过记录。原图没有它们不代表现在应该删除；以老项目木板的外观比例作参考即可。Top/0与JumpMushroom的既有接口不重排，JumpMushroom删板后的双向通行仍留用户自测。

当前每板宽3、厚0.2，顶面分别为(49.5,-3.5)、(49.25,0.5)、(36.5,3.5)、(17.5,8.5)、(32.5,3.5)。每板用三段Simple Sprite；`platform_4`切片10×10、PPU10，子对象scale=(1,0.2,1)。图片整格及透明区一起被压扁，细木板因此压成细线。

推荐恢复子图片的原始y比例，并用子对象偏移让**图片木板顶**对准既有Collider顶；保留五板的中心x、实际承载高度与宽度，Collider薄厚独立于图片高度。沿用Simple分段；历史Tight mesh不支持Tiled的问题已经记录，不能重用失败的Tiled方案。半格段只裁UV或用已有裁片，不模糊拉伸。

7～9空气墙的最小运行证据需同时记录玩家坐标、当前房间、主镜头、Ground/LeftWall/RightWall/SolidWall的GlobalObjectId或路径、实际接触法线、平台Effector、已加载/休眠房间和 `__RuntimeAbilityGate_*` 的enabled状态。后者在目标未就绪/资格不满足/单关模式时可以产生无Renderer实体门，当前静态Preview无法证明截图命中了它。

## 限帧与切镜的修复契约

建议Windows默认开启VSync（跟随显示器），关闭时提供60/120/144等帧率选择，开发用无限帧可独立保留。只在产品入口/设置变更统一应用，不能每个房间反复设定；现有测试临时pacing在结束时仍要恢复用户设置。

Unity官方说明桌面推荐VSync；VSync启用时不能再把targetFrameRate当作同时生效的硬上限。参考：[Application.targetFrameRate](https://docs.unity.com/en-us/engine/6000.5/script-reference/unityengine/application/targetframerate)。600fps约1.67ms/帧、100fps约10ms/帧；数字落差大不等于每次都有明显卡顿，关键是切镜时是否出现超出所选预算的长帧及连续丢帧。

实施后仅采序章A→B、B↔C以及FirstStep→BrokenRoad的短段：记录中位、P95/P99及最大帧耗时，并区分首次加载与缓存命中。源码切镜会触发邻房驻留刷新、场景注册和接触内容重绑，这些只是排查候选；没有Profiler证据前不能宣布瓶颈。若锁帧后仍长帧，再按样本定向优化。此项不重开已收束的“编辑器持续低帧率”专题，也不自动授权长测。

## 实施范围、归属及回退

产品改动留在Windward：上述四个内容Scene、必要的ForestHost遮挡、FirstStep Room/default配置、五踏板图片和产品限帧接线；必要时同步当前本地妙搭采用基准，**不发布网页**。保持32房身份、Graph连接、GUID、既有能力与移动/跳跃/挥旗/死亡时序。

Entity/Player的单向平台和墙贴靠属于平台模板可复用行为候选。按包内 `unityfarm-change-routing.md`，本次先在Windward修复直接受影响的本地行为、另记回流评估；不编辑PackageCache、Templates~、基线hash，不自动改框架仓库、发版或部署模板。

实施前逐文件保存原字节与SHA，另存本次拟撤的三块Collider、背景格、平台子Transform及起点配置清单。回退按该清单定向恢复且保护后续修改，禁止Git reset/整目录覆盖。正式存档及用户已签收内容不参与回退。

## 分步实施与最小验收

1. **先处理明确残留**：A房三碰撞、B/C双向踏面、FirstStep左默认点及旧黑条。保存重开核对；检查新点支撑/净空/危险与稳定ID。
2. **平台与动作**：五板恢复显示比例、顶面对齐；排除单向平台墙技；普通墙左右贴靠与滑墙逐帧核查。7～9在此步骤逐点读取真正命中对象后修，尚未定位的对象不能盲删。
3. **荆棘外露**：可见危险和触发轮廓一致，触碰受伤、从相邻安全踏面经过不受伤；死亡后回正确基线。
4. **帧率策略**：启动、设置变更、切镜、死亡/恢复均保持设置；短段记录帧耗时，结果区分限帧效果和加载尖峰。
5. 每批C#按AGENTS通过Unity MCP显式请求编译，确认本轮编译/域重载和新API/MVID后读Console；资产修改经MCP刷新。只跑新增/直接相关的短测试：普通墙、单向平台上下穿越/下落/侧擦、透明安全墙动作资格回归；不全程序集/全图通关。
6. 实际输入限于本次9点及相邻接口短往返、死亡恢复；不测Flying/Travel暂缓房，不代签JumpMushroom或全路线。人工交接须先完成编译门槛，交付后不再改触发编译的资源。

## 本轮证据和限制

- [序列化读取脚本](inspect_serialized.py) / [五房摘要](serialized-audit.jsonl)：离线读取，未写Unity资产。脚本pose按本次场景的平移/缩放读取，不是通用旋转几何求解器；显示是否真正活跃以后续UnityPreview证据为准。
- [UnityPreview碰撞和Tilemap摘要](unity-preview-audit.json)：五个内容Scene，未启动物理运行或真实角色输入。
- [残片实际启用状态](retained-hierarchy.json)、[B/C接缝射线](prologue-return-seam.json)。
- [可见图层Sprite检查](visible-sprite-audit.json)：四房44层检查，无已占格的null Sprite；不证明逐像素视觉与物理边界相同。
- [ForestHost共享图层](forest-host-maps.json)、[黑条格清单](host-black-strip-cells.json)、[FirstStep荆棘/背景抽样](firststep-background-cells.json)。
- [来源指纹及截图索引](provenance.json)：静态来源和附件身份，非构建签收。
- MCP只读查询确认工作区为Windward、FrameworkScene干净、非Play/非编译/非更新，target=-1/vsync=0。临时Preview均在finally关闭，未保存内容Scene。已有Preview上下文未清理或接管。
- 一次临时内存C#查询因BoundsInt枚举不支持LINQ Cast编译失败，改为foreach后查询成功；没有写C#脚本，不是产品编译失败，也不冒称本轮已做产品编译验证。
- Git终检仅新增本方案目录。未改业务资产，因此不要求/不宣称本轮重编译和运行验收。

## 实施接续指令

可直接使用：

> 按 `docs/design/planning/screenshot-issues-20261115/README.md` 实施本次九图问题的推荐修复。先读AGENTS、当前状态及实际包内Unity验证规范，核对本方案事实仍成立；保留32房身份、既有手感和暂缓边界。先修已证实残留/接缝、FirstStep起点/黑条/荆棘、BrokenRoad五板显示及单向平台墙技，再定向复现7～9并按实际碰撞来源修复，落实限帧与短段帧耗时检查。主动编译和最小回归后将实际结果写回实施回执；不全量/长测、不框架升级、不提交推送/构建发布。

保存本方案不代表实施、框架回流、测试扩展或发布已获批准；用户后续明确授权同一对话实施时可直接接续，不要求另开对话或重复审批已明确的推荐范围。
