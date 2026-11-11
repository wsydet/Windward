# 老项目对照与底口删板回执 · 2026-11-09

## 用户最新决定

- 2 / 序章C：用户判断应当可通。保留地形与W能力条件，列为按正确走法复测；历史失败保留，不凭用户判断改成实测通过。
- 3 / JumpMushroom：允许删除底口右侧单向平台。本轮落实为覆盖名义回落缝的两块相邻原生踏板，世界位置(18,14)、(19,14)。不是全房其他右侧平台。
- 1 / FlyingMantis、4 / TravelWithMantis：先对照老项目图和来源，判断是否为设计缺陷；不改这两房布局。

## 1、4 的老项目对照

老项目为 `C:/Users/wuyu/My/Mountain`。本轮只读原文件并复核既有来源证据：Flying所用30份文件、Travel来源审计2922份文件均与保存的SHA256匹配。见 `old-source-20261109-hash-verification.json`。

下面两张原图是从老项目场景、Prefab覆盖、纹理UV/PPU和矩阵复原的静态图，**不是本轮启动老项目取得的运行截图**。未打开/导入/修改Mountain工程。

### FlyingMantis

![Mountain原版静态复原](../flyingmantis-old-source-20261106/mountain-original.png)

[当前网页原图](web-failure-illustrations-20261109/FlyingMantis-web.png) · [当前批量保存渲染](../batch-writeback-20261107/FlyingMantis-saved-render.png)

当前失败涉及的上层横板，原版里已经存在。抵消整房平移(8.5,5.75)后，X=[158.5,170.5]、Y=[94.5,95.5]这一整段实体与当前保存场景完全一致，没有发现此处多烘焙一层墙或缺少原踏点的证据。

不能据此说整房原样未变：顶部保护边和右口附近确有适配差异，已单列 `FlyingMantis-old-current-solid-comparison-20261109.json` 的 routeReviewDifferences。对比使用本轮MCP读取的活跃主体Box与老原生碰撞格的轴对齐区域并集，排除整房位移；不包含载具、隐藏墙行为或能力时序，不是可达性证明。

历史 `S3-flying-mantis-route.md` 已证明旧几何的载具→原上弹蘑菇→右检查点→右出口可以走通，也明确记录过错误挥旗方向与方向窗口导致失败。但该历史成功**没有覆盖当前待验的Top/3上层分支**。

判断：横板本身是原设计，当前记录不足以认定Top/3分支存在设计缺陷。优先查正确入侧、载具/蘑菇相位和反冲/墙跳衔接，同时将顶部/右口改动作为独立影响项；暂不削横板或补平台。

### TravelWithMantis

![Mountain原版静态复原](../travel-with-mantis-preview-20261107/original-gameplay.png)

[当前网页原图](web-failure-illustrations-20261109/TravelWithMantis-web.png) · [当前批量保存渲染](../batch-writeback-20261107/TravelWithMantis-saved-render.png)

原版同样存在左高台、起伏顶棚、右侧机关承接区。抵消整房平移(9.5,7.75)后，本次撞击的X=[181.5,184.5]、Y=[156.5,158.5]上壁与当前完全一致。扩大到X=[177.5,205.5]、Y=[149.5,160.5]的上层返回区域，主体几何差集仍为空。原/当前全房接口附近仍有其他差异，不能扩大为全房无变化。精确区域比较见 `TravelWithMantis-old-current-solid-comparison-20261109.json`。

历史 `stage2-travel-upper-20261030.md` 覆盖下口→原载具/蘑菇→左高台；S3/S7另有经Crossroad绕行进入右上腔室的原路线，曾纠正“直接翻接顶柱”的错误假设。这些证据不代替本次左高台返回验证。

判断：本次撞壁不是当前适配新增的实体造成。更应先检查短跳/接墙时机、是否应借原载具/蘑菇承接或按既有回路返回。是否存在原设计容错不足或当前能力适配差异，仍需要真实走法证据；不凭一次撞墙判死关，也不先削原顶棚。

## 3 的实际修改

官方guard为空，Unity本轮开始已是Edit、FrameworkScene未脏，无原暂停玩家。使用Unity MCP修改并保存：

- Scene：`Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Forest/JumpMushroom_Content.unity`。
- 移除原生 `forest/tilemap-199283987` 的cell(-15,-10,0)、(-14,-10,0)，同时删除各自 `spawn--15,-10,0` / `spawn--14,-10,0` 的BoxCollider2D和PlatformEffector对象。
- 保留cell(-17,-11,0)、(-16,-11,0)及世界X16、17的左侧台阶，保留其他上部单向平台、默认点、检查点、门口、危险区和图。
- 贴图矩阵中含(1,-1.25)局部偏移；核对实际位置后按cell与精确原生对象身份操作，未误删依赖房间中同cell编号的休眠对象。

修改前场景备份为 `.utmp/jump-bottom-remove-right-20261109/JumpMushroom_Content.before.unity`。MCP保存、关闭、重开后确认两块视觉与碰撞消失、左侧台阶保留、场景不脏。已MCP刷新资源，无C#/asmdef修改，因此没有新增脚本编译需求。

证据：`jump-right-platform-removal-20261109-write.json`、`jump-right-platform-removal-20261109-reopened.json`。

## 复测状态：启动前被预检拒绝

为避免覆盖完成槽位，尝试通过现有严格Profile底口入口创建一次独立测试；没有导入旧档、种入事件、补发能力或修改试玩模式。

`RoomTrial.Capture`通过，但完整 `EmberLevelTrialSession.Start` 的场景预检拒绝：默认点/Bottom0/Right2支撑、Bottom0接口留空区以及依赖房间默认点/Top3/Left4支撑或碰撞报错。Probe.Start在进入Play前抛错，最终play=false、trial=false、cleaning=false。完整消息见 `jump-right-platform-removal-20261109-preflight-rejected.json`。

这些错误涉及本房及依赖房间，不能全部归因于删板，也不能据此证明是既有问题；没有本轮删板前同入口完整Start对照。未用authoringReview、incomplete-interface或其他启动入口绕过校验。

因此本项状态为：**平台已按用户选择删除、保存重开验证完成；回落、上行及保存恢复的运行复测尚未完成。** 相关双向接口历史证据保留，新布局两方向均待复测。当前未发布新网页，网页原截图仍显示删板前版本。

## 最新状态与保护

Unity保持Edit、FrameworkScene干净，没有新测试轮次启动。上一轮已完成存档继续保留，仅作为最后完成记录，不把126死亡/11收集当本轮新运行状态。

本批67个来源保护文件中仅上述Jump场景发生授权变化；其余66个不变。Mountain来源不变。新删板尚未同步网页设计快照或发布。1/4保持调查状态，2按用户判断列为走法复测，所有历史失败不抹除。
