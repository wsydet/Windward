# 第一关候选微调v2（2026-11-05）

用户授权：候选内部保持原黑色填充，材质交界不要明显描边，靠近屏幕边界指定不收边，表现画外仍有地块。只改已有候选，正式关卡不替换，更新临时文档。

候选仍为Assets/Game/Development/Windward/ArtMigrationPreview20261105/PrologueA/PrologueA_NewArtPreview.unity，GUID与场景身份不变，没有加入正式Room图。上轮Scene完整备份保存在.utmp/first-room-new-art-20261105/refinement-v2/candidate-before.unity；上轮证据目录的candidate.json与PNG仍为v1历史，当前以refinement-v2下JSON和图片为准。

本轮仅为182格手动指定同一材质图库中的图形，新增16份候选用锚点对齐手动Tile定义，路径ManualOverridesV2/Fixed-000～015.asset。117格黑色填充、85格材质交界、41格画外延伸、2格局部原轮廓，分类重叠。45个自动格保留稳定种子，其余203主体格手动固定（含v1的21格），122格告示牌和装饰不变。所有370可见美术格继续来自新版图集，不恢复旧SourceTile或旧PNG引用；公共29规则、变体池与原183份候选Tile定义保持。

以原Unity场景的实际图形作为美术选择依据：各材质独立选图，没有跨材质借图。画面边界与材质交界的连接意图不等同于同材质八邻域，因此显式固定手动图；不通过假占格、额外实体或公共规则放宽来隐藏描边。真实空气侧的原外缘保留，只有画外延伸一侧不画收口。后续编辑不可对这些格子盲目重新自动铺设；applied.json逐格记录了原因、图形与引用，可作为网页迁移的显式手动覆盖依据。当前未改网页或冻结rooms.json。

真实Unity保存重开检查：全部占格与每格Matrix保持；未选中的美术记录一致；实际Sprite与指定清单一致；407项受保护的原场景、冻结数据、既有候选Tile/meta等指纹变化0。相对正式原版Scene仅4个视觉Tilemap与4个Renderer序列化段不同，其他所有组件段相同，包括GameObject/Transform/MonoBehaviour/Collider，248格独立碰撞不变。无项目C#/asmdef或框架修改，已MCP资源刷新并确认非编译／非更新、原FrameworkScene干净。没有Play或全量长测试。

最终PNG来自保存后的真实UV/世界顶点提取，最近邻像素投影。相对原版整图4个显示像素（2个原生像素）不同，即0.00099%整图／0.00362%可见美术区域；差异仅为前轮已有rocktile2_4透明漏点修整。三版对照与局部细节已列图。该指标只衡量静态素材投影，不代表运行、玩家遮挡、光照、相机或功能验收。

本轮没有使用失败的OverrideGeometry路径；Console可能仍保留v1构建阶段历史错误，v1最终固定Tile此前已经修复。当前没有清Console、删除素材、覆盖正式关卡、提交推送或发布。后续以本候选与applied.json续接，保留显式手动美术意图；未获后续采用指令前不替换正式关卡。
