# JumpMushroom Bottom/0 回落原因核对 · 2026-11-09 r98–r102

结论：属于**双向底口配置与已确认原生阶梯的整合冲突**。缺口生成公式正确，已确认设计内容和Unity保存/运行内容一致；不能靠刷新、重建生成平台或重复加载解决。本轮未改产品代码、设计JSON、关卡布局、端口配置、Graph或能力；未标记“已修复”。

## 核对链

1. 开始实际核对原Play20仍暂停VeryClose(342.964,92.640)，同Run、118死亡/11贴纸，与r97一致；未Start/Stop、未导入旧档。
2. JumpMushroom使用已确认r4。approval.json列出的build.py、room.png、comparison.png、seam-mapping.json、seam.png五个SHA256均匹配。r4构建脚本仅移除右侧x>=32的平台，入口阶梯保留。
3. 写回目标batch-writeback-20261107/JumpMushroom-target-local.json明确包含四块原生单向踏板，全部启用、碰撞1×0.3、offset.y=.35、usedByEffector=true。台阶cell为(-17,-11)、(-16,-11)、(-15,-10)、(-14,-10)，不是本轮生成物。
4. 当前整房坐标与目标一致：原目标框(21,22)映射到(12.5,12.5)，位移(-8.5,-9.5)一次；右侧两板原位置(26.5,23.5)/(27.5,23.5)对应当前(18,14)/(19,14)，碰撞中心为(18,14.35)/(19,14.35)，顶面14.5。没有重复位移或运行加载复原错误。
5. Bottom/0的Aperture为X=[15.5,19.5]，bottomExitGapOffset=2；角色宽1，因此生成器预留回落缝X=[17.5,18.75]，宽1.25。Regions仅生成左侧BeforeGap=[15.5,17.5]与右侧Landing=[18.75,19.5]，不会在缝内补平台。MissingRegions又主动保留originalLandingSupports占用，不会删除原阶梯。
6. 原生两板的碰撞X=[17.5,18.5]、[18.5,19.5]，覆盖整个名义缺口。缺口在生成层存在，但被保留的关卡内容挡住。证据Jump-r98-source-and-generated-supports.json、Jump-r98-confirmed-source-supports.json、Jump-r102-cause-verdict.json。

## 为什么此前预检没拦住

此前严格Capture/Analyze证明了图与能力路由配置合法，不等于全部实际回落通道净空通过。Capture本身没有逐段读取原场景碰撞来验证这条下行缝。Placement的IsPermittedLanding另外允许已登记的原生单向薄支撑；这也不能代替独立的出口净空检查。应将“路由预检通过”与“实际接口可返回”分开记账，本项仍失败，不能因bidirectional=1计通过。

## Unity MCP实走复核

从当前Run执行正式Save→Return→Enter已有JumpBottom0Review独立入口，只作测试准备；没有历史归档恢复。
- r99实际D/A走向名义缝：限时结束仍接地，(17.984,15.39)，crossings=0，健康100。
- r100 D短按/中立定位未发生横向移动；bodyX=[17.484,18.484]并非完全位于名义缝内，文件已明确bodyFullyInsideGap=false，不能当“精确居中已验证”。
- r101持续D尝试进一步定位仍停在同点，健康100，无回落或跨房。保留原始输入与限时失败。
这些实走确认该接缝当前未通；静态碰撞覆盖足以说明名义缝被占用，但没有把局部测试扩大为所有可能路线严格不可达。

## 本轮处理与边界

修正了验收记录中的问题分类和测试范围，没有修改设计来迁就测试。在保持现有实体/碰撞布局和真实能力的条件下，没有能让本名义缺口通行的生成层修复：
- 删除/停用/裁切原板碰撞，会改变已确认玩法布局；
- 移动或扩宽接口/新增回落口，会改变已确认接口；
- 增加下穿能力或强制角色穿过单向板，会改变能力条件。
这些均未执行，留待统一设计处理。Fly上层与C长缺口没有重试。代码未改，因此未触发脚本编译；Console当前错误0，67保护文件指纹changed=[]。没有发布网页。

## 最新现场与存档

原Play20暂停JumpMushroom底口阶梯(17.984,15.39)，接地、速度0、健康100，无死亡/恢复进行中。LevelId windward-passability-jump-bottom0-review-20261109；同Run e0eb80d3608d45d69eb8e62eebe3c535。118死亡、11贴纸、实获FW/event保留，本轮死亡0。
SaveAsync→ReadAsync成功；导出earned-after-jump-bottom-cause-review-20-r102.bin，2192字节，SHA256 f849602ee05a0ee5c6401bc54e2a46ea06951163105dca9d8d365359d3ee7cd5，实文件匹配。最新现场见current-state.json，不应重复启动或恢复旧档。
