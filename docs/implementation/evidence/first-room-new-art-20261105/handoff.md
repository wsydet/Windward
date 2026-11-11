> 最新已完成候选微调v2，当前Scene已更新；本文件以下为v1历史。请先读[当前接续](refinement-v2/handoff.md)。

# 第一关新版瓦片预览接续（2026-11-05）

状态：独立候选已制作并保存重开；待用户审阅差异，未替换正式关卡。

原版：Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031/Prologue/PrologueA_Content.unity。
候选：Assets/Game/Development/Windward/ArtMigrationPreview20261105/PrologueA/PrologueA_NewArtPreview.unity。
没有创建正式RoomDefinition／图入口，不能将这份含保留身份的美术副本加入正式房间图或直接当新的关卡身份使用。

本轮按用户“第一关”采用序章PrologueA；不是森林首关FirstStep。读取Unity真实Tile/Sprite/UV/矩阵，不重导出冻结rooms.json。三套主体：dark-earth-29 163格、earth-stone-29 49格、grey-earth-29 36格。248主体格中227自动稳定种子，21同库手动指定（20格薄L弯mask3/6/9/12，1格mask95）。2处原rocktile2_4使用已修1透明漏点的新版内角；不是本轮新绘。

122格告示牌、支杆、苔草、石头、杂草等全部匹配新版图集原生像素。为保留现有逐格告示牌拼接与物件位置，候选固定Tile使用新图集精确裁片，未强制改成整物件位置或自动规则。候选内另存对齐锚点的规则Tile，规则／图集／稳定种子内容来自正式新版图库，保留旧特殊Anchor，避免0.125格漂移。未修改公共规则代码或全局资源。

370可见美术格全部换源；原独立248格碰撞层不动，机关／平台／MonoBehaviour／Transform／GameObject及其他组件序列化段与原场景相同。候选场景仅4个Tilemap与4个TilemapRenderer序列化段改变。39项原场景／冻结数据保护指纹变化0，每格矩阵变化0，规则实际Sprite与计划不符0。已MCP刷新资源、保存重开提取；未改C#/asmdef，未新增项目脚本，不需要本轮代码重编译。未Play、未运行全量或长测试。

一次构建时Sprite.OverrideGeometry被当前Unity拒绝，58个固定Tile已改为使用原生自定义Pivot重新创建Sprite，并重开核对位置与最终图像。Console旧构建错误保留，不能用该历史条目误判最后候选仍采用失败几何。最终可见片引用已指向修正Sprite；旧的本轮未引用Sprite子资产仅作构建追溯，不是旧项目来源。不得把中途模拟图当最终Unity回读图。

对照图取自最终保存场景提取，按照UV和实际世界四边形最近邻投影。整图差异5.25%，可见图形并集区域19.17%，不含玩家／光照／运行效果。主要问题：内部随机纹理明显、材质交界描边变重、底部自动封边。29形不覆盖所有薄转折，手动21格的原造型是有意保留，未把近似图加入自动池。待用户判断更统一或更贴近原版的优先级后再修候选，不要直接覆盖正式关卡。

未改网页、未发布、未替换正式场景、未删除旧资源、未提交推送Unity仓库。下次从replacement-plan.json与本候选续接，勿重跑拒绝覆盖的一次性apply-candidate.cs.txt。
