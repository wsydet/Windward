# J08 森林与山顶存量接口规范化（2026-11-01）

本批接续已确认的实体拼图与核心预览布局，不再修改布局。森林18房38口、山顶10房18口已全部采用v1；本批新制作森林36口/17房及山顶18口/10房，既有Wind/End宽口样板沿用。加上序章4房6口，当前32个源候选、62个端点、31条原拓扑边全部按标准对接。

这是功能/接口制作完成，尚未完成新的统一运行验收。未启动Play、旧F02定向诊断、全量测试、构建或正式采用/存档迁移。M0 6/6、M1 8/8、M2 1/6、J已验收3/9保留为历史分项口径，不能把旧几何下的运行通过算作本批新几何已通过；旧M3继续暂缓。

## 方案与身份保护

按40×23每屏、每边3槽求解实际边界和槽位。直接保留全部旧槽号会将森林部分口移远到数十米，该方案只读保留、未应用。最终方案通过少量显式槽号映射，将森林端点最大位移约7.16米、山顶约3.06米；保留既有标准宽口边界、方向、槽数与身份，连接世界锚点保持一致。

布局约束保留原边缘8米以外核心区域，并将远离接缝的检查点/默认点与关键内容纳入边界保护。接缝切除深度按旧边界预算扣除新边界向内位移；清理按现有1×1网格选中相交格，边界按整格产生小于一格的余量，不缩放或移动原Grid。

房间roomId/GUID、原内容场景GUID、原检查点ID、原解锁事件和能力Profile保留；所有原场景对象FileID保留。原地形/角色Transform未移动，只允许原端口和相机边界Transform同步。原14处端口字符串槽号有明确映射，端口组件仍复用原对象，不删除重建。

完整方案见 `current-map.json`、`fixed-slot-layout-proposal.json`（未应用）、`selected-layout-plan.json`、`construction-plan.json`；旧新键映射见 `port-key-mapping.json`。

## 实际修改

- 森林17份描述/场景、山顶10份描述/场景采用完整v1；清除旧EdgeSpans，明确Walk/Mechanism/Vertical类型，设置完整槽长触发范围及合法入口基线。MushroomForest保持1×2、Crossroad保持1×3，EndOfForest既有2×1保持。
- 同步Forest_Graph、Forest_AbilityMigration_Graph、Summit_Graph的端口引用与拼图排布，保持节点身份、原边序与方向、abilityEntrances及authoredWorldOrigin。同步受影响afterAbilityPorts和候选Trial的startPort；只修改候选引用，不迁移已保存的正式进度。
- 局部清理4162个选中格（森林3109、山顶1053），新增54份白盒支撑网格及碰撞。可接回原支撑的口做短平段和受限坡面；原本依赖机关或存在断面的口保留短接缝落脚，不把8米悬空挑战一律填满。竖向口以窄单向到达支撑保持上下通道开放。
- 选区内49个旧烘焙单向地形碰撞/旧接缝碰撞退出当前几何，保留其原对象和ID，不删除机关或危险区。原动作机关、载具、拾取与解锁对象不移动。
- 18个默认恢复点及22个检查点恢复位置随局部支撑同步；检查点触发器Transform及ID不变。Wind底口保留原危险横梁上方的到达高度，不移动或关闭原危险区。
- `WindwardRoomAuthoring.SyncEndpoints`补齐标准单槽口的完整身体横截面约束，统一从标准Aperture计算实际限制范围。既有序章6口同步该约束，序章地形/描述/编排保持。

森林制作影响共享能力图，不属于完全隔离的新场景。原运行证据继续保留，但其几何版本已被本批更新。旧验收C#驱动中的硬编码槽号以及J06 LoadedRoomIds/ActiveRoomIds断言，需要在统一测试准备时依本批映射适配；本批未运行这些历史诊断驱动。

## 本批静态结果与失败保留

代码通过Unity MCP显式请求编译，加载Editor MVID `9012e57f-5102-4e72-bdfb-7f878debc066`后读取Console错误/警告0；随后资产刷新和保存重开确认最新场景。

一次保存重开检查通过165项：62入口净空/支撑/真实触发和完整身体限制、32默认点、40检查点、31世界锚点对接；三主题拼图实体轮廓两两无内部重叠，共享森林能力图结构/端口阶段校验通过。检查范围是编辑期构造与引用，不是165项真实通行测试。新候选指纹见 `new-candidate-freeze.json`，本批结果见 `saved-reopen-check.json`。

32场景原对象ID均保留；原Transform变更仅发生在明确的端口/相机边界，新增286个场景对象记录，见 `scene-identity-check.json`。本批54个支撑包含16个单向Effector。

山顶首轮因新边界排除了起始恢复身体而整体回滚，加入远离接缝的恢复点边界约束后成功；森林首轮因Wind底口拟定到达点落在原危险横梁内而整体回滚，保持旧安全到达高度后成功。失败文件 `Summit-failed-072318.json`、`Forest-failed-072642.json`保留，不覆盖成功回执。早期只读测量遇到无Grid装饰Tilemap，后续明确跳过非地形对象；未写入资产。

森林成功执行时MCP返回空结果，先检查到实际Forest-applied回执与已保存文件，再完成重开核对，没有重复提交制作。成功结果见 `Forest-applied.json`、`Summit-applied.json`。

## 后续与回退

下一阶段收束J09创建器消费闭环/统一测试准备，再按统一范围测试实际通行、能力门禁、死亡与检查点复生、邻接缓存复用/到期/Stop竞态、长轴镜头和连续路线。不重启旧F02定向诊断。此批未宣称全部关卡可玩通过。

40900路径修改前指纹在 `evidence/puzzle-j08-forest-summit-20261101/before.json`；本批受影响文件原字节在 `.utmp/j08-forest-summit-20261101/before/`；正式隔离存储也在保护范围。回退按protection.json逐文件执行：森林描述/场景/两个共享图/受影响Trial为一组，山顶描述/场景/图为一组；还原本批同步的序章场景约束和唯一修改的Authoring.cs。新增NormalizationJ08ForestSummit20261101内的Mesh/meta属于本批；只单独处理这些新资产，不执行全局reset/clean。保留此前所有J04/J05/J06/J07和序章J08成果。

## 逐房映射

| 房间 | 新边界 x,y,w,h | 槽号改名（未列者保留） |
| --- | --- | --- |
| FirstStep | -23.667, -9.583, 40, 23 | 保持原键 |
| BrokenRoad | 16.333, -1.917, 40, 23 | 保持原键 |
| JumpMushroom | 16.333, 21.083, 40, 23 | 保持原键 |
| MushroomForest | 56.333, -1.917, 40, 46 | Left/3 → Left/2 |
| StandOnMantis | 56.333, 44.083, 40, 23 | Right/1 → Right/0 |
| BounceOtherWay | 96.333, 51.75, 40, 23 | Top/1 → Top/0 |
| StickerBehind | 96.333, 74.75, 40, 23 | Bottom/1 → Bottom/0 |
| FlyingMantis | 136.333, 74.75, 40, 23 | 保持原键 |
| LonelySticker | 149.667, 97.75, 40, 23 | Bottom/1 → Bottom/0 |
| DandelionBounce | 176.333, 67.083, 40, 23 | Top/1 → Top/2；Left/1 → Left/0 |
| Rest | 203, 90.083, 40, 23 | Bottom/1 → Bottom/0 |
| Crossroad | 203, 113.083, 40, 69 | Left/0 → Left/1；Right/3 → Right/4；Right/6 → Right/7 |
| BetweenWallDandelion | 243, 113.083, 40, 23 | 保持原键 |
| PlatformlessJump | 243, 143.75, 40, 23 | Left/1 → Left/2 |
| TravelWithMantis | 163, 128.417, 40, 23 | 保持原键 |
| FallingMantis | 163, 159.083, 40, 23 | 保持原键 |
| WindAboveMantis | 243, 166.75, 40, 23 | 保持原键 |
| EndOfForest | 283, 166.75, 80, 23 | 保持原键 |
| MoveWithCloud | -20, -13.833, 40, 23 | Right/1 → Right/0 |
| WallAndJump | 20, -6.167, 40, 23 | 保持原键 |
| FromWallToCloud | 60, 1.5, 40, 23 | 保持原键 |
| TwoCloud | 100, 16.833, 40, 23 | Right/0 → Right/1 |
| FollowCloud | 140, 24.5, 40, 23 | 保持原键 |
| JumpToOtherSide | 180, 39.833, 40, 23 | 保持原键 |
| FollowCloudToOtherSide | 220, 39.833, 40, 23 | 保持原键 |
| NearTop | 260, 47.5, 40, 23 | 保持原键 |
| VeryClose | 286.667, 70.5, 40, 23 | 保持原键 |
| Top | 326.667, 78.167, 40, 23 | 保持原键 |

最终保护核对：40900基线路径中40833未变，67个文件为本批预期修改；无新增缺失或意外修改，正式隔离存储未变。定义字段检查未发现非预期能力/进度配置变化：山顶10份旧描述保存时补出30个显式空Profile引用（旧字段缺省即null），语义仍为null，见definition-field-check.json；图身份/边序/方向/authoredWorldOrigin与入口声明均通过graph-identity-check.json。候选Trial仅MushroomForest_Left_Ready从Left/3映射到Left/2，其他试运行参数不变。Runtime MVID仍为8da03d6c-2e4f-4b95-b7da-5d00a049d4ba，Editor为9012e57f-5102-4e72-bdfb-7f878debc066，Console错误警告0；B02场景干净、仅1场景、无Play。

实际拼图轮廓导出：[森林](evidence/puzzle-j08-forest-summit-20261101/forest-assembled.png)、[山顶](evidence/puzzle-j08-forest-summit-20261101/summit-assembled.png)，均非原生截图。
