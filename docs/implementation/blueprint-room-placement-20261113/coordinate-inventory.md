# 坐标与初始化核查

2026-11-13；本任务的源空间/运行空间分工。正式源资产保持，运行 Graph 是独立投影副本。

|消费者|处理|
|---|---|
|ConnectionBoundary、默认/端口出生、Opening min/max、EdgeSpan min/max|会话 Room 副本一次性 ApplyPlacement；方向、尺寸、速度不加位移|
|Graph.Position / authoredWorldOrigin|前者只用于卡片排版，后者保留历史制作 min；均不作为目标中心|
|内容所有根、Rigidbody2D|WindwardRoomContent 的 -32000 Awake，在加载 lease 已登记时一次安置所有根及物理位置|
|检查点 RecoveryPosition|同一早期入口安置绝对字段，ID不变；Build继续使用合法入口的装配|
|Portal anchor/apertureMin/Max|早期入口投影；实际 Trigger 随根平移；方向和全身穿口判定不变|
|Camera、Confiner、RoomCameraPolicy|相机/边界Collider随根平移；ConfigureRoom读取投影 Room，Ready前绑定；现有规范版镜头继续禁用旧Confiner|
|载具、云、螳螂、塌落平台、世界复位|载具Awake(-1000)、Support(-500)、Presentation Awake和其他OnEnable均在内容安置后建立基线；不修改通用Entity生命周期|
|能力门禁|由已投影的 Portal anchor 创建；资格/单向性只影响通行，不影响物理邻接预加载|
|保护边共享|运行覆盖仅在同一冻结图且源相对位移保持时有效；制作SharedCovers先投影peer再映回当前房源空间，避免源坐标重合误裁墙|
|透明安全墙|实体根平移；保存的frame一起投影；cell索引保持房内坐标|
|区域、危险、地形查询|基于当前Transform/Collider；随根一次安置，不平移方向、速度、尺寸、Tile局部坐标|
|世界下界|取会话投影Graph的最低房框再减3，不按当前房下边误杀正常向下穿口|
|贴纸目录固定位置|目录仍保存源坐标；Pickup Awake将实际位置反投影后比较；迟激活对象也从本场景Content取得placement|
|保存|schema4显式保存checkpointRoomId/checkpointSourcePosition；组合记录和事务不变。恢复以稳定检查点身份核对房间后投影。1—3版房间记录保留的制作坐标可映射；身份不唯一拒绝且保留原档。schema4旧诊断记录仍保留能力迁移待办；旧代码明确不支持schema4|
|世界保存状态|三章Host的WorldResetScope._participants均为空；房内初始基线在安置后捕获。没有臆测重写任意WorldState JSON|
|试玩默认/指定点|默认点通过同一求解结果；检查点选择在源场景核查后转换为放置坐标；隔离单房仍先求完整图再裁剪邻域|
|制作预检|源Room对源Scene核查，按所属Scene筛选实际碰撞，防止源重合时其他房干扰；组合运行用投影副本|
|接口Draft/Panel、Creator、SyncEndpoints、SceneGuides、Thumbnail、网页JSON|继续制作/检查单房源坐标；SceneGuides禁止Play编辑；缩略图本来就是单房PreviewScene。未向源数据烘焙运行Delta，未改网页或发布|
|历史Acceptance脚本|保留原批次固定坐标含义；本轮专用验证记录独立，不复跑旧全图或暂缓挑战|

独立脚本引用初查见[内容脚本清单](content-script-inventory.json)，包含场景直接引用；Prefab内组件另通过实际非零位移加载核对。不能将脚本清单当作所有Prefab初始化已覆盖的证据。
