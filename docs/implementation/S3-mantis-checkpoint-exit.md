# 螳螂原检查点至物理出口连续候选

2026-10-22；Ember0.21.1/platformer-2d0.11.0，保持WindwardWaveTrajectoryCandidate。Mountain只读、不部署、不提交。

来源核对：room-reconstruction-catalog中的原检查点forest/1820702166/6271823670815076622/checkpoint-9025530827235013759世界位置59.96,61.93。旧复活代码以检查点Transform世界位置为原点，而非静态格顶或配置几何候选spawn；本次以该位置进行正式初始进场，不宣称S4复活业务已接通。此前63.45,61.65只是几何候选，不冒充检查点。

原螳螂房forest/1820702166与右邻forest/828152402（Bounce the other way）的实心格在X91接续，地面57.75、相邻顶棚底61.75；不是相机边界或安全区。新数据Migration/Mountain/s3-mantis-room-exit-extension.json保留两个父级来源、实际Tilemap文件/hash、邻房51个原静态盒、检查点与出口定义，构建前验证源hash一致。邻房后续机关不在本次范围。

PrepareMantisRoomExit以AssetDatabase.CopyAsset创建独立场景与配置，保留原场景/配置并绑定独立_scene。追加全部邻房原静态碰撞，Simple子显示器使用占位图；不改共享Sprite导入或碰撞体，不加生成支撑。新增product-mantis-checkpoint-exit，要求同一次会话从检查点下降到载具左台阶→真实挥旗→风驱螳螂→登乘→跳离→三层原阶梯→原出口X91→邻房原地形稳定落地8步，LaunchCount=0，明确不依赖P04-D01。

运行结果待补；只运行该新增连续组合，不重跑旧独立标签。P01/P04与S3未签收，手柄暂缓，听感待确认。

首次失败030324保留：下降实际自然落在原螳螂顶，p65.096,54.845、c65,53.405，支撑onCarrier=True持续，驱动只接受Y<54静态落地导致超时。实际平均59.030FPS、清理完成。修正驱动允许该真实自然登乘，再按A走离至左台阶；不改玩家、载具或原几何。

## 完整组合复验通过

原始报告 evidence/s3-carrier-probe-20261022-030654.txt，新增product-mantis-checkpoint-exit 1/1通过、0失败，CLEANUP COMPLETE=True。目标120，实际平均FPS75.931，fixedDelta约0.02，Input System合成键盘；不宣称稳定120或实机人工键盘观感。完整固定步轨迹同前缀 real-wave-route-Mantis-checkpoint-exit.tsv。

同一次正式会话：原检查点59.96,61.93→原下降通道→自然登上静止螳螂→A走离至原左台阶→D/J真实挥旗→自有风驱动→追赶重新登乘→普通跳离至原地形→右阶梯三层→跨X91物理通路→相邻原地形93.46,58.64，碰撞体SourceMantisExitAdjacentGrid-3，连续8步落地。载具LaunchCount=0，全程无中途改位、复活、重开或人工风。

报告中共享上层段保留的“not original checkpoint/full exit acceptance”文字只描述该段结束时的旧局部范围，之后EXIT断言为本次实际新增完整几何路线；该句不否定已记录的检查点起点和最终出口，也不用于宣称S4/S7/S8验收。本次“出口”为两原房间的物理接缝，不是森林全关结束或场景切换。相邻后续机关、美术/动画人工对照、S4检查点业务均未计入。

首次失败030324与轨迹不删除，修复为Editor路径驱动识别真实自然登乘，并非玩家或载具产品逻辑变更。evidence/mantis-checkpoint-exit-protected-20261022.json复核82个既有手感/配置/输入hash全匹配。Mountain始终只读，未提交、部署、推送。P04-D01、P01/P04、S3未签收，听感待确认、手柄暂缓。
