> **2026-11-01 用户否定当前规范化的破坏性改造与衔接质量**：停止沿现版地形继续扩展或推进J09，先恢复原路线基线并重做有限过渡。J08已清理4162个层格/停用49处旧烘焙碰撞，保留ID/Transform和165项静态检查不能证明玩法保留或衔接完成；最后162处补边也不能消除前批破坏。见[只读对照、恢复入口与纠偏原则](terrain-recovery-review-20261101.md)。本轮未自动回退或继续补墙；顶底五槽及编辑器布局保留，先完成合理过渡后统一测试，不回F02。下方制作完成表述不等于用户认可或衔接验收通过。

# J08 局部地形收口制作（2026-11-01）

用户授权先修实际地形收口，使声明出入口和拼图一致；明确不把全部缺口直接封墙，先完成功能后统一测试，不回F02。本批先制作StandOnMantis、BounceOtherWay、StickerBehind、FlyingMantis四关，再扩展到全部32个源候选。当前62个声明接口、31条原拓扑、v2顶底5槽/左右3槽及预览布局保持。

## 已保存的制作

32份内容场景新增162处局部地形，使用原关卡贴图：89处开口侧边、27处侧口接地、14处接顶、7处竖口与原地形的接回、21处边角外侧短边，以及4处旧侧通路收口。不是沿矩形外围铺整圈墙，也没有逐段填满原209段采样疑点。

- 62个声明接口继续以固定槽Aperture限定，横口8米、侧口23/3米或原连续槽宽。开口侧边位于槽外，不缩小净宽；角上接口采用外侧短边，保持原槽宽，不把到达身体挤出空间。
- 有原地面/顶面可接回时，局部补边接回原地形；竖口支撑和原短落脚保持，不把原机关挑战铺成连续平地。
- 仅4处有地面支撑的旧通路选择性收口：StandOnMantis左下旧通路、左上检查点旁旧通路，BounceOtherWay顶口旁旧侧路，LonelySticker旧侧路。检查点旁使用0.25米薄边，恢复身体和原触发器均未移动；Bounce侧边在外侧接回，避免挡住顶口到达点。
- 其余205段边界采样按开放天空/框外原地形、坠落与危险区、没有地面支撑的空气区保留，不将“矩形边界未检出碰撞”一律当成应封墙。这些是制作分类，不是玩家必定无法越界的运行证明。
- 原机关、载具、危险区、拾取、解锁事件、检查点及恢复点不移动；原地形格、Grid和Tile Anchor不修改。新增区域使用原生BoxCollider2D与原贴图SpriteRenderer，几何允许精确非整格尺寸，不强改原Grid来迁就槽长。

原图集裁剪Sprite直接平铺会报错，初次四关制作已暴露并保留该错误。本批在项目目录新建4份Full Rect Sprite资产，复用原Texture和原Sprite裁切范围，未修改原图集导入设置。四份资产重新加载后的平铺复现检查无错误；162处新增地形的渲染范围与碰撞范围一致。旧错误日志在console-history-before-clear.json，记录后才清理Console；刷新、新Sprite复现、编排窗口刷新后Console错误/警告0。

## 验证与实际边界

通过MCP资产刷新、保存重开165项编辑期构造检查：62开口净空/到达点/触发同步、32默认点、40检查点、31世界锚点对接；三图凹凸轮廓没有内部重叠，共享能力图引用有效。original-actor-overlap.json确认新增地形与原机关/危险物当前碰撞形状没有重叠；没有模拟其完整运动轨迹。

render-collision-preview-check.json确认162处新增地形的图像/碰撞范围一致、32张预览的内容依赖指纹和绑定引用均为最新。预览直接由当前保存场景和宿主背景重新捕获，保留全部旧图片。

这是功能/地形制作保存结果，未启动Play、实机路线、F02、全量测试或正式采用/存档迁移。实际跨口、非接口越界行为、角口、坠落/复生、机关运动、邻接缓存和镜头仍在统一验收范围，不以本批静态结果宣布全关可玩通过。M0 6/6、M1 8/8、M2 1/6与J已验收3/9保持历史口径，旧M3暂缓保持；下一可继续J09消费闭环/统一测试准备，不能恢复旧F02定向诊断。

本批仅原生场景/资源修改，没有C#源码变化；通过MCP导入和保存重开验证，不需要为纯资源批次重新编译。最后B02仅1个干净场景，无Play/编译/导入；编排窗口选中森林的StandOnMantis。

## 失败与纠正

山顶首批新增地形占到相邻房间NearTop恢复位置，整批回退；补全跨房间恢复身体保护后保存成功，未移动恢复点。四处候选补边因此撤销。

边角补边第一批临时检查同时打开不同主题，导致原点重叠产生跨主题假阳性；改为按主题限定碰撞范围。另将Bounce旧侧路的短边置于外侧，避免侵占顶口到达身体；修正后保存重开和原机关碰撞检查通过。failed-Summit-*、failed-Corners-*保留；后续结果不覆盖失败。

若地形、边界或图集引用后续再变更，必须重新捕获受影响预览并比较内容指纹；不得只改接口而留下旧取景图。

## 证据、保护与回退

[全部32关前后对照](evidence/terrain-mouths-20261101/before-after-review.html)：可切换修复前/后、显示新增区域、按主题或英文关名筛选，均为静态场景渲染，非实机截图。黄色框是制作范围，不表示已经完成真实通行验收。

[证据目录](evidence/terrain-mouths-20261101/)包含construction-plan.json、各批applied-*.json、saved-reopen-check.json、original-actor-overlap.json、render-collision-preview-check.json、scene-identity-check.json、protection.json与逐关preview-*.json。补边方式与每段保留原因均在construction-plan.json；第一阶段四关的原地形与J08支撑数据在four-terrain-sources.json。

4682条基线指纹保护通过：4470份正式隔离存储和全部WindwardFlow源码未变。32场景所有原对象FileID、原Transform和原组件序列化内容未变，仅SceneRoots加入新根；新增648个对象序列化记录（162组GameObject/Transform/Renderer/Collider）。32份定义仅修改截图引用。未改原能力/出生/检查点/接口数据，也未提交Git或发布。

初始原字节备份在.utmp/terrain-mouths-20261101/before；追加接回与角口事务分别有before-returns、before-corners快照。回退本轮按主题恢复内容场景和截图引用，只处理本轮MouthClosure20261101内的4个新Sprite及其meta、新捕获预览（旧图保留）；不删除旧J08/H5支撑或其他历史成果，不执行全局reset/clean。

## 逐关制作覆盖

| 房间 | 新增局部地形数 |
| --- | --- |
| PrologueA | 3 |
| PrologueB | 6 |
| PrologueC | 6 |
| PrologueD | 2 |
| FirstStep | 3 |
| BrokenRoad | 3 |
| JumpMushroom | 3 |
| MushroomForest | 6 |
| StandOnMantis | 8 |
| BounceOtherWay | 7 |
| StickerBehind | 6 |
| FlyingMantis | 9 |
| LonelySticker | 2 |
| DandelionBounce | 3 |
| Rest | 5 |
| Crossroad | 24 |
| BetweenWallDandelion | 4 |
| PlatformlessJump | 5 |
| TravelWithMantis | 3 |
| FallingMantis | 4 |
| WindAboveMantis | 8 |
| EndOfForest | 3 |
| MoveWithCloud | 3 |
| WallAndJump | 5 |
| FromWallToCloud | 3 |
| TwoCloud | 5 |
| FollowCloud | 4 |
| JumpToOtherSide | 4 |
| FollowCloudToOtherSide | 4 |
| NearTop | 3 |
| VeryClose | 6 |
| Top | 2 |
