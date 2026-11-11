# 2026-11-09 r66–r97 未验连接与反向补验

继续原 Play20，同 Run e0eb80d3608d45d69eb8e62eebe3c535；开始前实际核对暂停状态，与 r65 保存一致。没有 Start/Stop，没有导入历史归档。仅使用真实键盘输入、现有 FW/房间能力和真实事件 forest.unlock.wall-tech.v1。序章使用原装 Legacy W（无 F），不扩大为正式 Profile 采用。

## 本轮新增通过

共 19 条反向接口获得实际输入、跨房及健康落地证据；逐条 JSON 为 reverse-connections-20261109-r97.json，19条全部健康100。

| 范围 | 新增反向通过 | 返回与证据限制 |
|---|---|---|
| MushroomForest → JumpMushroom | Left/4→Right/2 | 从上层经原中层、右岸、下层实走返回。r68直接下落死亡一次，正常完整恢复后，r69实用F慢落尾段回下层，r70跨房落稳；前向r52保留。 |
| WindAboveMantis → Crossroad | Left/2→Right/2 | r71反向，r72/r73接续返回并越过入口台阶。 |
| EndOfForest → WindAboveMantis | 西通道→东通道 | r74普通走未完成；r75正常跳跃反向落稳；r76步行受台阶阻挡，r77跳跃返回End落稳。 |
| Crossroad → Rest | Bottom/3→Top/3 | r78原缺口向下落稳；r79墙跳至第二木台，r80墙跳+F回弹回Crossroad。 |
| Bounce → StandOnMantis | Left/2→Right/1 | r81跨房，r82越台阶落稳；r83回Bounce落稳。 |
| FlyingMantis → StickerBehind | Left/0→Right/1 | r84反向、r85返回落稳；不涉及Flying上层。 |
| Dandelion → FlyingMantis | Left/0→Right/0 | r86跨房碰原侧蘑菇弹射；r87高度目标不匹配限时，r88实际93.39高度稳定落地；r89返回Dandelion落稳。 |
| Rest → Dandelion | Bottom/0→Top/4 | r90沿原左缺口回落，落稳(216.95,85.89)。只新增反向，前向沿用历史。 |
| 序章 C → B | Left/1→Right/0 | r92反向、r93回接；C内部长缺口未参与。 |
| 序章 B → A | 原web左口→原web右口 | r94反向、r95回接。 |
| 山顶隔离 FW 候选 | 九条相邻接口反向全部通过 | R1–R7及R9侧向实走；R8 VeryClose Bottom/0经原缺口回NearTop Top/4，健康落地。只证明局部接口反向，不代表从章末连续倒走所有房间，也不替代云到期等辅助机制验收。 |

山顶候选 R1–R9 对应：WallAndJump→MoveWithCloud、FromWallToCloud→WallAndJump、TwoCloud→FromWallToCloud、FollowCloud→TwoCloud、JumpToOtherSide→FollowCloud、FollowCloudToOtherSide→JumpToOtherSide、NearTop→FollowCloudToOtherSide、VeryClose→NearTop、Top→VeryClose。
原10房Legacy及正式路线未采用或修改，原主线10房/9前向通过结论保留。

## 新发现的未通过项

JumpMushroom Bottom/0→BrokenRoad Top/0 **未通过**。端口声明bottomExitGapOffset=2，但对应右偏移处仍有原生踏板支撑：forest/tilemap-199283987/spawn--15,-10,0 等。r91真实步行至(18.43,15.39)仍接地、crossings=0。Jump-r91-declared-gap-obstruction.json保存支撑碰撞。此证据说明当前尝试未实现回落，不是整个房间严格不可达证明。没有禁用碰撞、穿透、强制移动、添加能力或删除平台。此项单列待处理，不能仅凭图bidirectional=1判通过。

Flying右岸→Top/3、序章C内部长缺口继续按用户要求保留最后统一处理，本轮未重新尝试。

## 测试准备与保护

新增的均为隔离测试Level/Trial入口：森林WindAboveLeft2、EndWest、BounceLeft2、FlyingLeft0、DandelionLeft0、RestBottom0、JumpBottom0；山顶ReverseReviews R1–R9。沿用原图/配置/身份，先严格Capture/Analyze再创建，authoringReview=false且allowIncompleteInterfaceReview=false。正式Save→Return→Enter只作为独立测试准备，不算自然通行，不授予事件、不恢复旧档。

产品C#、设计JSON、已确认布局和正式路线未改。67个保护文件SHA256复核changed=[]；新资产通过Unity MCP刷新，未改C#，无需脚本重编译。最终Console错误0。失败与限时中间段不覆盖、不冒记为独立成功。

## 最新保存及接续

原Play20暂停于VeryClose右岸(342.964,92.640)，接地、速度0、健康100，无死亡/恢复进行中。当前独立LevelId windward-passability-summit-fw-reverse-9-20261109。累计118死亡（本轮新增1），11贴纸、实际FW与事件保留。SaveAsync→ReadAsync完成并导出earned-after-reverse-connections-20-r97.bin；2194字节，SHA256 bbece24682d774f2246d1387928c931eb36b18d8cc7287c1f7354943547ed462，实文件哈希匹配。current-state.json为最新现场。

仍不能宣称33关全验收：上述三项未通过/暂缓，原Legacy/正式路线采用、正式整章与章际/结局保存闭环及未覆盖辅助机制仍保留。23/33仅来源房实际输入覆盖，隔离山顶候选另计。本轮无妙搭发布。
