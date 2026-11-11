# Windward 渲染图层规则（2026-11-04）

## 状态与已确认原则

用户已确认图集与图层方案并授权接入Unity及网页。本文件现为项目制作约定：8个世界Sorting Layer已登记，图库与来源已接入；普通装饰在玩家下，玩家前遮挡独立。正式房间尚未迁移，不批量修改其Renderer或布局。

用户已确认：**区分普通装饰与玩家前遮挡。普通装饰在主体上、玩家下，只有明确指定的遮挡装饰才放在玩家上。** 同一素材可按放置用途选择这两种角色，不复制PNG，也不因素材名叫“前景”便一律盖住玩家。

已确认的主体覆盖关系为：主体＜主体覆盖装饰＜玩家。主体装饰是无碰撞、独立占格的绘制层；原内部透明像素继续露出主体。所有图层采用相对语义，不能由材质颜色、素材原图文件名或物理Layer编号决定前后。

下方8个Sorting Layer名称与顺序已登记。层内Order为制作约定：本轮已接玩家100、风线30、烟尘102及攻击相对身体+1；其余具体Tilemap／物件在逐房迁移时按本表配置并验收，不以本轮接入代替关卡运行验证。

## 接入前的项目基线（历史核对）

- `ProjectSettings/TagManager.asset` 只有一个Sorting Layer：`Default`（ID0）；GameObject Layer另有WindwardPlayer，位于索引8。这是两套不同的用途。
- 从冻结网页副本引用的33个已保存场景读取到1046个显式序列化Renderer排序记录，Sorting Layer均为ID0。其Order出现-5、-4、-3、-2、0、1、2、3、4、5、6、10、20、490、500。关卡主体绑定一般为Order2，装饰常见-5～0及3～5。
- `Assets/GameResource/Player/Windward/WindwardPlayer.prefab` 的Sprite子物体当前为Default／Order0。这是已保存Prefab值，不是本轮Play或未保存现场的实测。
- 运行时代码：`WindwardFieldPresentation`创建风线时写死Order4；`WindwardTransientSprite.Initialize`创建移动烟尘时写死Order5；`PlayerAttackVisualSession.Sync`将攻击表现设为与身体相同Sorting Layer、Order为身体+1。贴纸表现及若干制作脚本也有独立排序来源。
- 当前枝叶工具`WindwardLayeredDecorations.ValidateTarget`要求背景与主体在同一Sorting Layer，仅比较Order。采用本方案的跨Sorting Layer布局时，必须同步修改该校验，不能直接改TagManager后仍沿用旧条件。
- 本轮证据为磁盘场景、Prefab、配置与源码读取；未打开或切换场景、未调用Play、未读取编辑器未保存状态，也未重导出冻结rooms.json。

证据副本及结构化结果见 `docs/implementation/evidence/canonical-atlas-preview-v1-20261104/layer-audit/`。

## 已登记Sorting Layer顺序：从后到前

| 顺序 | 建议名称 | 内容 | 建议层内Order |
|---:|---|---|---|
| 1 | `WW_Backdrop` | 天空、最远景、房间底色及远景视差 | 底色-100；远景0；近一档远景100 |
| 2 | `WW_Background` | 三类规则背景、枝叶背景、背景枯木／树木／根须／光点 | 规则背景-20；摆件0；背景光点20 |
| 3 | `WW_Terrain` | 主体地形、主体“其他”木块等可用实体外观 | 主体0；局部实体补片10；碰撞专用Tilemap禁用Renderer |
| 4 | `WW_TerrainDecor` | 明亮苔草、森林草边、普通前置碎屑、普通藤蔓／叶片、无碰撞覆盖 | 覆盖苔草-20；草边0；普通摆件10；碎屑20 |
| 5 | `WW_WorldObjects` | 平台、机关、危险实体、可交互物、告示牌等 | 平台／支杆0；机关与危险实体10；交互物20；场景风线30 |
| 6 | `WW_Actors` | 玩家、敌人、载具及其局部表现 | 敌人0；玩家100为初始建议；复杂角色内部使用SortingGroup及小范围子Order |
| 7 | `WW_ForegroundOcclusion` | 关卡明确标记“可遮挡玩家”的藤蔓、叶片等 | 默认0；只在需要遮挡的位置使用，不作为普通装饰默认层 |
| 8 | `WW_WorldHints` | 必须可读的世界提示、交互标记、目标／检查点标记 | 标记0；关键提示10 |
| 独立体系 | 现有UI Canvas／EUI层 | HUD、对话、菜单、遮罩及GM | 沿用框架UI层级，不拿世界Order值与Canvas值比较或重排UI |
| 仅编辑器 | Scene辅助显示／Gizmos | 保护边、入口、碰撞调试框 | 不作为正式游戏美术层，不因辅助Renderer的Order10／500决定正式排序 |

同一Sorting Layer内才按Order比较；更前面的Sorting Layer优先级不会被后层的高Order跨越。使用SortingGroup时，角色内部组件的相对排序与外部整体排序分别管理，不能在整个房间根节点套一个SortingGroup来吞并所有分层。

为减少同层同Order的偶发遮挡，发生真实重叠且有前后要求的对象应使用明确子Order或局部SortingGroup。不要用随机Z偏移、层次面板兄弟顺序或任意增大Order作为规则。

## 素材系列与放置层独立

- 图集回答“这张图属于哪个材质／物件系列”；放置记录回答“它在此处位于谁前后”。一张藤蔓图可放普通装饰层，也可明确指定为遮挡层，共用同一个Sprite。
- 前景藤蔓三段及枯木下方两片前景叶片的**建议默认放置角色为普通前置装饰**（WW_TerrainDecor）；需要遮住玩家时，放置实例显式选WW_ForegroundOcclusion。用户已确认两类区分，具体实例不在本轮批量重分。
- 泥土／森林主体使用WW_Terrain；同图集中的手动特殊边角跟随所属主体层，不因“仅手动”改变视觉层。
- 主体其他木块需要与实体地形视觉一致时使用WW_Terrain，不把它们当无碰撞装饰；保持既有碰撞行为，另行按正式资源定义核对。
- 告示牌与补杆保持同一视觉层；若使用多Sprite组合，整体锚点和内部顺序一起管理，不能让牌面与杆落到不同的全局Sorting Layer。
- 玩家前遮挡应避开危险判读区、落脚点及必须阅读的提示。关键标记放WW_WorldHints；不在本轮新增淡出或遮挡检测玩法。

## 游戏物理Layer与编辑器逻辑层

GameObject Layer／LayerMask负责碰撞过滤、射线和相机剔除等；Sorting Layer／Order负责渲染顺序；Rendering Layer另用于渲染特性。它们不能共用一个编号表或按同名自动绑定。

本次不改WindwardPlayer索引8、不调整Physics2D碰撞矩阵、地面检测Mask、机关触发器或相机CullingMask。以后若单独细分Ground／OneWay／Hazard／Trigger等物理Layer，应先审计对应Motor、Sensor、触发器与配置，再按明确迁移清单实施，不能随美术分层批量改掉。

网页使用稳定的视觉角色标识和层内子Order，映射到Unity实际Sorting Layer顺序；不能把Unity的SortingLayerID数值直接当可比较的前后大小。规则占格以同逻辑绘制层和同材质连接组计算；同一视觉层可含多张Tilemap，不允许跨材质自动连接。主体碰撞层保持独立，Renderer关闭。

## 本轮实际接入与验证

35张图集、932个命名Sprite与958条逻辑引用已接入，15套29形及22个手动分类共用一套来源。Unity新入口为“Windward／关卡／新版图集与图层图库”。原生尺寸与Pivot、实际纹理像素、规则／手动引用和915份既有候选GUID已核对；所有Development既有资产GUID也保持。前后层比较已改为SortingLayer实际顺序值＋Order，普通装饰和显式遮挡共用同一Sprite。

项目URP离屏预览使用现有Sprite-Unlit-Default着色器并显式绑定各预览Sprite纹理；同一藤蔓在玩家下／上两种场景以及风线／烟尘函数均通过。未修改关卡、未进入Play。详见[实际回执](../../implementation/evidence/atlas-layer-integration-20261104/handoff.md)及[分层实图](../../implementation/evidence/atlas-layer-integration-20261104/unity-layer-preview-labeled.png)。

## 维护与后续关卡迁移验证

1. 先审阅35张来源图集候选及本图层表，确定正式目录、切片、放置角色和排序名称。
2. 进入Unity前读取当前相关技能、官方guard和正式编译验证规范，保护未保存现场。导入新PNG及稳定命名的Sprite子资产，保留新规则资产和固定手动Tile的GUID；旧SourceTile、原关卡引用及旧PNG/meta暂不迁移或删除。
3. 候选工具的Sprite加载需从单PNG路径读取改为明确的图集＋Sprite子资产键，不能继续用LoadAssetAtPath<Sprite>(图集路径)随意取第一片。规则、变体、手动Tile和装饰材质的全部Sprite引用都需按映射重绑。
4. 图层校验应按SortingLayer实际顺序值＋层内Order比较；同步整理硬编码风线／烟尘等运行时来源。C#／asmdef修改后主动请求Unity MCP编译并确认完成和Console，再做授权范围内验证。
5. 最小验证覆盖：原像素／PPU／Pivot、图集各Sprite和变体选择、背景＜主体＜主体装饰＜玩家、显式前景遮挡、提示可读性、角色多Sprite排序、风线和烟尘、装饰不增碰撞、保存／Undo与网页映射一致。需要场景试铺／Play时，按届时授权执行；当前不因方案而修改关卡。
6. 全部关卡迁移后，才按已登记计划整理正式原素材并删除无引用旧资源。

## 官方依据

- [Unity 6：2D Sorting](https://docs.unity.cn/6000.0/Documentation/Manual/2DSorting.html)：Sorting Layer、Order、Sorting Group与同优先级的排序行为。
- [Unity 6：Layers](https://docs.unity.cn/6000.0/Documentation/Manual/Layers.html)：GameObject Layer及LayerMask体系。
- [Unity：Sprite导入设置](https://docs.unity3d.com/ja/6000.0/Manual/texture-type-sprite.html)：Multiple切片、PPU、Pivot和Point等设置。

