# Rest / PlatformlessJump / WindAboveMantis 预检修复（2026-11-10）

用户授权范围：先区分配置与布局问题；设计 JSON、原地形布局不改，能通过配置/登记解决的直接修复并真实 FW 实走，布局改动先给方案。本轮起始为 Edit、无活动 Trial/清理/编译，guard=null；未重复启动或恢复旧档。

## 原因与配置修复计划

| 房间 | 原因 | 配置改动 |
|---|---|---|
| Rest | 优化后的原薄单向平台未登记；顶口落点过近洞口左墙 | Top/3 到达点 (240,124.41) → (240.25,124.41)；登记现有顶/底口薄单向平台；预检规则支持显式登记的原顶口薄平台 |
| PlatformlessJump | 默认/恢复坐标不在现有台阶有效支撑范围；Left/2 落点贴入右侧台阶 | 默认及检查点恢复 (258,155.41) → (259.25,155.41)，保留检查点触发物位置和身份；Left/2 (256,152.41) → (255.75,152.41) |
| WindAboveMantis | Left/2 落点贴入右侧台阶；停用的旧生成出口未移除 | Left/2 (256,176.41) → (255.75,176.41)；只删除未声明、停用、无子物体且仅 Transform/Box/Portal 三组件的旧生成触发器 |

PlatformlessJump 同类停用 Top/2 旧生成触发器一并清理。所有候选落点已在原场景静态试算通过。原地形、Grid、房框、机关参数、运动轨迹、检查点触发区域、拾取/解锁及有效连接保持。原薄平台保留实际 Effector、碰撞和图像，不用登记豁免墙体。

源备份 `.utmp/neighbor-preflight-20261110/before/`；基线指纹 `baseline-files.json`；诊断 `diagnosis-before.json`。上文为实施前记录；实际保存、编译及按键结果见下方追加记录。


## 实施、落盘与复测结果（2026-11-10，本轮完成）

本轮预检遗留属于配置/登记问题，未发现需要通过改布局才能解除的预检问题。已按上表保存三房定义及场景；旧停用触发器只删除 PlatformlessJump 1 个、WindAboveMantis 2 个。Rest 原顶/底口薄平台仍是原实体，新增显式登记，并将严格支撑识别扩展到原顶口薄平台。设计 JSON、原地形、机关参数、载具轨迹、房框、接口锚点和连接拓扑均未改动。

### 验证范围与结果

| 连接/路线 | 本轮实际结果 | 证据 |
|---|---|---|
| Rest Top/3 ↔ Crossroad Bottom/3 | 双向真实按键通过，crossings=2 | play-Rest/top-roundtrip.json |
| Rest Top/3 → 原检查点 → Bottom/0 → DandelionBounce Top/4 | 全段实走通过，原检查点实际触发，health=100 | play-Rest/top-to-bottom.json |
| Rest Bottom/0 ↔ DandelionBounce Top/4 | 原下行缝回落、真实墙跳返回并在 Rest 原台阶落稳 (218.083,104.39)，crossings=2 | play-RestBottom/bottom-roundtrip.json |
| PlatformlessJump Left/2 ↔ Crossroad Right/5 | 双向通过，并跳上原检查点台阶 | play-PlatformLower/lower-roundtrip.json；同目录 frames.jsonl |
| PlatformlessJump Left/0 ↔ Crossroad Right/3 | 双向通过 | play-PlatformUpper/upper-roundtrip.json |
| PlatformlessJump 默认点 → 上口 → Crossroad | 原台阶、墙跳、向右挥旗的左向回弹接原薄平台；完整实走成功，health=100，无新增死亡 | play-PlatformDefault/default-to-upper.json |
| PlatformlessJump 原检查点死亡恢复 | 实际触碰原危险后恢复到 (259.25,155.39)，ground=true、health=100、recoveries=1 | play-PlatformDefault/native-checkpoint-recovery.json |
| WindAboveMantis Left/2 ↔ Crossroad Right/2 | 双向通过，并越过原入口台阶 | play-WindLeft/left-roundtrip.json；同目录 frames.jsonl |
| WindAboveMantis 东通道 ↔ EndOfForest 西通道 | 双向通过 | play-WindEast/east-roundtrip.json |
| WindAboveMantis 默认点 → 原检查点 → 实际载具/蘑菇/花 → 右岸 → EndOfForest | 完整实走通过；登载具后在原蘑菇触发 HasRider=true / LaunchCount=1，随后接花、补旗并健康抵达 End (298.770,184.39) | play-WindDefault/WindAboveMantis-wind-board-mushroom.json、WindAboveMantis-carrier-to-flower.json、WindAboveMantis-flower-right-bank.json、default-to-EndOfForest.json |
| WindAboveMantis 花的风场门禁 | 两花在风中 InWind=true / LaunchEnabled=false，风消退后恢复，实际输入检查通过 | play-WindDefault/WindAboveMantis-both-flowers-wind-cycle.json |

六条连接共十二个方向均有本轮实走证据。所有入口为严格 Profile FW、includeNeighbors=true、authoringReview=false；沿用正式 Main 试玩生命周期和隔离进度。events=[]，未种入解锁事件、未伪造门禁、未传送玩家、未写玩家速度。FW 来自既有解锁后分支图的真实 Profile 资格；这不代表从序章开始完成全程事件解锁的复测。

WindAboveMantis 早期从载具上直接挥旗/脱离载具的尝试失败、两次死亡恢复，以及 PlatformlessJump 早期挑战危险失败均保留在各目录 frames/commands 和 route-attempt 文件中。Wind 最终按历史成功记录复核走法：在静态支撑约 (264.2,184.39) 先向右发风，再追上实际载具，骑至原蘑菇弹射后接花；不能把早期没找到走法记为设计缺陷。既有 bounded real-key 驱动只替换本次输出路径后复用，不覆盖历史证据。

### 邻房贴纸目录遗漏：额外配置修复

实走扩大邻接加载时发现 4 条 Awake 异常，原因是上批整房归位后 AdoptedStickerCatalog.asset 仍登记旧世界坐标：Falling 的 forest-sticker-9 差 (+42,0)，Travel 的 forest-sticker-1/11 差 (0,-1)，Between 的 forest-sticker-8 差 (0,+4)。只将隔离采用目录坐标同步为场景现有位置；实物、身份、类型、原始来源、触发器不动，保持 RequiresFixedPlacement=true、13 定义/11 点。未改原 Legacy 目录。

- forest-sticker-9 → (207.5,166)
- forest-sticker-1 → (207.5,153.25)
- forest-sticker-11 → (175.75,152.75)
- forest-sticker-8 → (259.5,144.75)

见 pickup-static-diagnosis.json / pickup-runtime-after.json。同步后实际重载 Crossroad 全部一跳邻房，5 个拾取身份均正常存在，LastError=null；非当前邻房 Ready=false 属休眠状态。Console 错误/警告为 0。本轮未额外宣称这 4 张贴纸实际收集保存通过。

### 保存与规则核对

- 代码修改后已主动 MCP 编译并确认新程序集加载、域重载完成；Editor MVID=27a0459c-28a6-4c3e-bbba-2f881011fcd8，见 compile.json。
- 原 CrossD 扩大一跳邻接预检 9 条问题已消除，expanded-preflight-after.json errors=[]；11 个严格入口最终 Capture/Analyze 和 Graph.Validate 全部通过，见 final-capture.json。
- landing-rule-tests.json：原登记顶口薄平台通过；取消登记、关闭 oneWay、改厚墙均拒绝。未扩大实体墙豁免。
- saved-reopen-check.json：保存后重开三房，各实际到达点 CheckPoint.Safe=true、ReservationObstacles=0；检查点恢复点再次检查。
- layout-protection-audit.json：三房剩余几何/Transform/渲染参数与基线一致；52 个 Tilemap 的格子、贴图索引解析后语义一致（Unity 保存会重排内部索引表，不能用原始字节变化声称改了地形）；4 份既有 Graph 资产字节一致。房框、连接及设计 JSON 未改。
- 本地连线蓝图 connection-blueprint.json / connection-blueprint.svg / index.html 已同步本轮结果；既有 special-pair 蓝图入口也添加本轮链接。未进行线上发布、提交或推送。
- 结束为 Edit、无活动 Trial/清理、无本次探针虚拟键盘。未恢复旧游戏存档。

本轮三房的预检遗留已收束，无待审批的布局改动方案。此结论限于本轮列出的连接、默认/原检查点路线和风场门禁；不覆盖全 33 房所有收集支线或全流程，其他历史待办（Flying、用户自测 Jump 等）按原记录保留。
