# 蒲公英探头语义、独立原型与原房间验证

2026-10-20，Ember0.20.5 / platformer-2d0.10.0；冻结认可WaveTrajectoryCandidate。新增独立原型、场景、配置与Editor验证，未修改玩家方案、运行手感、PackageCache、旧项目或全局碰撞矩阵。

## 旧探头不是玩家实体障碍

只读来源：

- `Mountain/Assets/Prefab/Temp/Pugy.prefab:15`：子对象collsion位于层11，Tag=Pugy。
- 同文件37行起：BoxCollider2D为1.5×1.5、偏移0、非Trigger；77行起的独立Rigidbody2D为Dynamic、gravityScale=0。
- `Mountain/ProjectSettings/TagManager.asset`：层3 Player、8 WindArea、9 Machine、10 MachinePlatform、11 Pugy、12 Cloud。
- `Physics2DSettings.asset` 的小端32位碰撞矩阵第11行是 `0xffffe900`：与0 Default、3 Player、6 Edge、7 WindEffect、9 Machine、10 MachinePlatform、12 Cloud均不碰撞；命名层中启用8 WindArea、11 Pugy，另启用未命名13～31。
- `Mountain/Assets/Prefab/Wind.prefab:17,101`：风是层8、Trigger。因此与风的交互产生触发检测，不提供实体支撑/冲量。

不能仅因探头是非Trigger就把它复制为Default层障碍。Windward候选使用独立同尺寸Trigger探头加来源识别查询，保留当前玩家侧的非阻挡、风检测行为，不照搬旧层编号或动态刚体。原房间两探头相距6.5，无彼此接触。本轮不宣称还原任意未命名层对象或重叠动态探头之间的碰撞。

原弹射盒也是1.5×1.5、偏移0；原默认禁用的CircleCollider未启用。探头与弹射盒分开，弹射关闭不影响风与占位检测。

来源哈希、解析后的矩阵和原地图引用在 [原房间输入](../../Migration/Mountain/s3-dandelion-original-room.json)；生成工具 `Tools/Build-WindwardDandelionRoom.py`，没有写旧ProjectSettings。

## 独立资产与真实原坐标

- `Assets/Game/Development/Windward/WindwardDandelionCandidate.prefab`
- `Assets/Game/Development/Windward/WindwardDandelionRoom.unity`
- `Assets/Game/Development/Windward/WindwardDandelionRoomConfig.asset`

正式Unity API创建，不覆盖既有资产。场景来源为森林 `forest/1778836078`（LevelChip-Platformless Jump）：330个原碰撞格合并为40段行盒，世界变换只烘焙一次。两株保留(258.5,153.75)、(265,153.75)，原1.5×1.5范围不动。采用颜色块标记，正式蒲公英美术/动画/声音/CM3仍未接入。

局部测试起点(250,155.5)在左台阶，不冒充原检查点。其余方向蘑菇、塌陷平台、隐藏墙表现、检查点逻辑和视觉地图尚未加入，此场景不能用于整房间或整关签收。

## 失败原样保留，输入方案修正

1. [首轮](evidence/s3-mushroom-20261020-153603.txt)：起点立即跳，至第一株时已下降到左侧触发区。真实接受位置约(257.24,153.95)，输出(-15,10)，符合旧分区；随后第二株触发超时。修正测试输入为先跑到原台阶边缘x≥251再跳，没有改速度或位置。
2. [第二轮](evidence/s3-mushroom-20261020-153805.txt)：两株均中央上弹成功，但第二株后直接向右不足以登顶；轨迹显示在原右墙x≈270.46进入wall-slide后滑落。保留原失败和落点，不降低台阶或提高弹射。下一次测试加入已存在的首次竖直墙跳，形成新的实际可行局部组合；这不是对历史完整解法的签收。
3. [第三轮通过](evidence/s3-mushroom-20261020-153952.txt)：两株接受位置约(258.28,155.15)、(264.86,155.02)，均请求(0,15)；右墙竖直墙跳资格可用，真实键盘墙跳后落到x271～274、顶面156.75原台阶。每株一次接受，最终尾段清理。

三轮分别保存 `*-dandelion-original-room.tsv` 与 `evidence/short-edge/*-dandelion-original-room.tsv`，不覆盖失败。修改范围是输入测试步骤，未发现需要修正产品数值的证据。

## 风中穿越探头

[单独通过报告](evidence/s3-mushroom-20261020-154146.txt)：真实产品风场覆盖第一株，等待其关闭弹射后，键盘沿原左台阶跳入并穿过探头范围。穿越采样均无GroundSupport、ContactWall=0，无弹射接受；风销毁且玩家离开后弹射恢复。

该项使用原房间/原机关几何，但风由诊断工具布置为2×2；不算通过原挥旗自然生成风的完整关卡解法。它验证旧探头不阻挡玩家的语义及原型风门控，没有使用直接TryEnter代替碰撞。

两项成功运行清理均完成。目标120FPS，局部通路实际平均96.087FPS，风中穿越101.206FPS，固定步0.02秒，Input System合成键盘；不声称稳定120或实机手柄通过。全部源脚本编译Console错误0条。

蒲公英累计7个唯一标签最新通过，不是单轮7项全量运行；此前P06的43项不重复计入本轮。113份机制来源、原物理设置与Prefab哈希一致，另有既有P06保护审计。19实例目录仅将本房间两株标为独立场景已放置，其他17株仍未放置。

## 剩余边界

保留P01/P04载具阻塞；载具只是占位识别，没有接弹射或签收机器接触语义。后续仍需蒲公英动画/音频/CM3、自然挥旗风的组合、更多原房间、多碰撞体与生命周期专项，T07塌陷平台，以及S4完整复位、S7完整原解法。S3未签收，Mountain只读，手柄暂缓，未提交或推送。
