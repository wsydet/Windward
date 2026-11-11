# JumpMushroom 用户草稿写回（2026-11-05）

用户授权采用 Downloads/Windward-地形草稿-2026-11-05.json 中实际编辑的 JumpMushroom，保存 Unity 后同步原网页。文件包含其余关卡历史/校准状态；只处理本关。既有六关保持。

待执行范围：原 Scene 内按草稿放置411主体格、504装饰格、主实体411格及既有隐藏实体332格、原生平台16格与35危险视觉格；保留蘑菇机关、检查点、危险Entity、拾取和秘密墙运行身份。网页白框不生成Unity实体墙，清理已明确删除的旧保护工具和裁片。顶部新增Top/4显式v7口；旧Bottom/0未在portEdits中修改，保留既有v6解释。Right/2及其邻关/图的兼容问题按用户要求待后续单独处理，不自动断开或重配连接。无Play或长测试。

备份与输入：.utmp/jumpmushroom-writeback-20261105/；before.unity/meta、before-room.asset、baseline-before.json、user-draft.json。正式写入前检查源SHA及未保存场景，按保存重开后的真实结果续写本回执。

## 已保存与核对

实际只修改JumpMushroom原Scene与RoomDefinition，并生成本关新预览图；1295个受保护Scene/Room/Graph资产中其他1293份保持。顶部新增Top/4显式v7四格出口，Bottom/0保留既有v6八格（用户portEdits未修改底口），Right/2原定义/Portal与邻关连接完整保留。新增顶部口未自动配对。原Room/Scene GUID与roomId保持。

主体411格、主碰撞411格、装饰504格、危险视觉35格、可见原生平台8格已写入，共1369个格位保存重开核对。隐藏旧地图的332实体与8平台保留原数据、停用状态；未启用或重建。409个规则格需保留原像素尺寸并修正原网格0.25格锚点差，采用独立DraftAligned1597529677规则资源，未覆盖旧规则。所有1369格的原生像素和世界矩形均与网页候选一致；projection-verification.json中geometryErrors/pixelErrors均为空。

清理40个草稿已删除的旧裁片/保护工具对象；不生成网页白墙。19个Game运行组件JSON保持（蘑菇机关、秘密墙、危险Entity/Trap、3检查点、拾取物、相机/内容、旧Portal、解锁触发）。原生平台实际Effector/Collider保持，按所绘木板顶对齐。默认出生未落入实体；两危险区参数不变，原危险美术与Box覆盖本身并非逐格对应，本轮不扩大原生危险范围，明细见preservation.json。未做Play、路线通行或恢复长测试。

当前采用快照unity-7da55282c4447b20b555，含7关。Unity内AdoptedArt20261105/UnityProgress.json和JumpMushroomResourceMapping.json已导入为TextAsset。无C#/asmdef修改，仅MCP资源刷新、保存重开核对；FrameworkScene保持干净，Console error0。冻结rooms.json不导出，其他六关内容/草稿保持。

网页同步增加可选unityPorts元数据回读实际端口版本，避免底口被默认解释成v7；仅新行提供该字段，其他房间行为保持。上一轮已授权的顶层保护边参考绘制顺序一并发布；边框位置的泛化反馈仍未定位，不能宣称全项目位置修复。网页类型检查、precommit、生产构建及本机显示通过，浏览器error0。独立网页提交a33aeb9已推送origin sprint/default，发布7704507065691589913正在部署，等待finished与线上复核。

## 线上加载接续

a33aeb9／7704507065691589913已finished且commit匹配，但独立线上核对页停在启动阶段；平台错误日志为空，CDN脚本200。未将该次发布完成扩称线上显示通过。最终保持完整Unity副本字段不删减，改platform.ts：Vite将unity-baseline作为独立5.03MB不可变静态JSON输出，prepareAssets显式读取，platformJson保持相同返回。编辑器模块由21.51MB降为16.49MB；同快照、同7关、同完整数据。之前尝试精简重复交接字段未发布，已恢复。类型检查、Lint/提交检查及生产构建通过，无框架升级。

加载修正提交6258bd7／发布7704510485756316928已finished。继续核对发现网页路由的/assets地址返回HTML，因此最终改为相对发布模块CDN目录解析Vite输出的JSON文件名；不把HTML路由当数据源。最终提交d2cfcac已推送，发布7704511240256982273已finished，commit匹配且error_logs为空。静态JSON的HTTP200／application/json／snapshotId／7关／SHA与本机全量数据一致已确认。完整数据字段保留，未修改Unity。独立线上页面正在初次载入，尚未扩称显示通过。

## 最终交接状态

Unity写入、保存重开、引用与像素几何核对、采用JSON保存及导入完成。最终网页发布d2cfcac／7704511240256982273 finished，commit匹配、error_logs为空。网页采用副本与UnityProgress完整字段一致，同快照unity-7da55282c4447b20b555；前六关逐行不变。

线上独立页多次停留在初始素材载入，未捕获浏览器错误，之后核对tab会话不再可用（包括最终tab16）。本轮没有取得加载完成后的线上画布证据，因此不能宣称线上视觉验收通过；online-web.png为未完成加载的中间截图，不能当完成证据。已确认线上JSON HTTP200、application/json、7关、snapshotId及SHA一致；本机实际1710项显示和浏览器error0已核对，local-web.png为本机证据，unity-saved.png为保存Scene原像素投影。后续应在普通浏览器实际打开第7关复核显示，不反复清缓存或覆盖草稿。未把此问题归因于缺授权，也未升级/重配CLI或改权限。

用户下一步：单独打开JumpMushroom考虑Right/2兼容。保留原Right/2 Portal、到达点、邻关和Graph，未宣称通行通过。Top/4新口未自动接邻关；Bottom/0旧v6口解释保持。运行玩法/恢复验收仍待用户安排。
