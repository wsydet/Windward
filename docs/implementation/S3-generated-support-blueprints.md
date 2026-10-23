# 原载具房间：Tile 生成支撑的重建规格

2026-10-20。继续原关卡静态准备；S2听感待确认，手柄暂缓，正式S3未接线或签收。当前手感与Mountain保持不变。本地框架package.json仍为0.20.4，尚无本轮可消费的新版本。

## 覆盖与来源

[支撑规格目录](../../Migration/Mountain/s3-generated-support-blueprints.json)接续[10份载具房间输入](S3-carrier-original-room-packets.md)，按`mapId + cell`去重，得到：

- 60个唯一生成支撑：36个在载具本房，24个仅作为邻房内容被引用；森林49个、山顶11个。
- 10张含生成点的Tilemap；它们的组件分类均为`visual-only`，但生成的Prefab带实体碰撞。
- 22段共线连续顶边，仅用来核对接缝与覆盖范围，不合并或替换60个原碰撞盒。

60是本次房间包选取范围的数量，**不是三关生成平台总数**。同一支撑可以被多个房间引用，后续构建只能按稳定ID生成一次。

所有生成点均引用`Assets/Prefab/platform_5.prefab`，来源GUID为`68f00d58e3ade574786049a638e4ce6f`。LeftPlatform、InsidePlatform、RightPlatform三类RuleTile的默认与各规则都指向该Prefab，规则变换为Fixed；本次相关Tile矩阵、朝向矩阵和世界线性变换均为单位矩阵。因此可以从已解析的格子锚点直接推算初始碰撞盒。

## 原平台配置与放置

| 项目 | 来源配置 | 重建约束 |
| --- | --- | --- |
| GameObject | 启用、Layer 0、Tag `Platform` | 在新项目通过正式配置建立对应碰撞关系，不直接复制旧ProjectSettings |
| SpriteRenderer | 禁用 | 平台图片由Tilemap显示；不能再开启生成Prefab图片造成重叠 |
| BoxCollider2D | 启用、非Trigger、尺寸(1,0.3)、偏移(0,0.35)、EdgeRadius 0 | 顶面在生成原点上方0.5，底面上方0.2，左右各0.5 |
| Effector关联 | Box启用UsedByEffector，未使用Composite | 保留独立碰撞盒及单向处理，不能把一排图块替换为普通实心墙 |
| PlatformEffector2D | 启用、UseOneWay=true、Grouping=false、SurfaceArc=179.5、旋转偏移0 | 上穿、下落、侧接触与接缝分别验收；不自行加下穿输入 |
| 摩擦/反弹 | SideFriction=false、SideBounce=false、SideArc=1 | 不因为补碰撞而引入侧面黏附或反弹 |
| ColliderMask | UseColliderMask=true、Bits=4294967295 | 仍需结合全局Layer矩阵；不能由此推出所有对象一定发生碰撞 |
| Rigidbody | Prefab及这些Tilemap本地均未声明 | 已记录局部事实，不替代运行时attachedRigidbody/父链检查 |

Prefab保存的根位置是`(-1.25,0,0)`。旧`RuleTile.StartUp`明确重新赋值生成对象的localPosition、localRotation和localScale，位置来自格子锚点与规则变换；**不能把-1.25再次加到格子世界位置上**。目录逐点存储推算世界范围和来源，未改旧Prefab。

例如Wind above Mantis房间中的一排生成平台顶面为Y=176.75，X覆盖247至251，来自4个独立盒；另一排X为277至279，来自2个独立盒。这与此前检查点支撑证据一致，不因本次重建输入改变检查点或落点。

## 玩家与机器的接触规则不能混为一谈

来源方法正文及行号已存入目录：

- 玩家`Platform` Enter取第一个接触法线，要求`normal.y > 0.9`且自身speedY≤0，设置落地并清负Y。
- 玩家Stay额外要求平台Transform原点低于玩家原点0.5；满足后才设置`isOnPlatform=true`。Enter本身不设置这一标志。
- 玩家退出任意Platform即清落地并清`isOnPlatform`；源码没有按剩余平台接触集合判断。跨相邻盒时是否产生短暂标志变化，取决于实际Enter/Stay/Exit顺序。
- 机器的Platform Enter/Stay使用严格`normal == Vector2.up`；Stay也有0.5的原点高度差要求，退出任意Platform清`isOnGround`。

这是旧规则证据，不要求消费项目复制旧控制器或照搬潜在回调缺陷。后续验收应同时记录接触集合、法线、实体Y速度和落地标志，不能只看几何上“有一排平台”就认为承载已通过。

### 有条件的Stay边界推导

已解析旧玩家碰撞盒的底边相对玩家原点为`0.848868 - 1.67/2 = 0.013868`。假设Y缩放为1、盒底与平台顶面精确接触且没有解算分离，则：

`玩家原点 - 平台原点 = 0.5 - 0.013868 = 0.486132`

此值未超过Stay要求的0.5。它只是一个需要实测的条件边界：旧工程DefaultContactOffset=0.01，但真实接触分离、姿态和回调相位不能从该常量直接推出。因此**不据此认定旧版必定掉落或无法落地**，也不调整Windward当前碰撞体、重力或手感去满足这个源码不等式。后续从下方穿过、下落接触和横移过接缝三个入口分别采样。

## P01与原路线验证补充

P01载具碰撞修复除了实体墙/地面，还需要核对本来源单向平台：从下方上弹应允许穿过；从上方下降应能站住并继续受风横移；带乘员时支撑速度与碰撞约束仍只能提交一次。这里增加的是**来源验收输入**，没有新增“已复现的单向平台接口缺陷”结论。

使用[原房间输入](S3-carrier-original-room-packets.md)时，保留这些生成平台与跨房检查点；尤其不能只生成solid分类Tilemap而遗漏所有visual-only图层的支撑。正常落地、接缝、短离台、返程清理与死亡完整复位分别记录，后者仍归S4。

## 本轮验证

[生成工具](../../Tools/Build-WindwardGeneratedSupportBlueprints.py)已执行成功，[审计](evidence/s3-generated-support-audit.json)记录60个稳定ID、36/24范围归属、22段顶边及输入哈希。与此前独立检查点专项重叠的24个支撑，推算碰撞范围逐坐标一致。

154份既有来源证据、13份本次直接来源和162份输入文件哈希核对通过；这些集合存在重叠，不相加宣称独立文件总数。111份受保护玩家方案/配置等文件保持一致。读取了旧Physics2DSettings用于证据，没有复制或改写它。

本轮仅生成JSON、工具和记录，没有创建Unity资产、执行Refresh/编译/Play或构建，没有签收单向碰撞、P01或S3。下一步实际验证需等待S2相应出口与契约交付，再在独立场地用这些来源尺寸和原房间完成。
