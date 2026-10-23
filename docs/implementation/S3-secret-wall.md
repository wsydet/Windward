# 隐藏墙原视觉与生命周期候选

2026-10-21。Framework 0.20.5 / platformer-2d 0.10.0，玩家保持 `WindwardWaveTrajectoryCandidate`。新增项目自有 `WindwardSecretWall` 与独立 `WindwardSecretCrossroad` 场景/配置；没有修改模板、PackageCache、当前玩家手感或Mountain。

## 原规则与接线

旧 `Assets/Script/WallSecret.cs` 仅在Player进入后启动淡出：每帧alpha减`Time.deltaTime/fadeTime`，最终0；没有离开恢复，也没有关闭Collider。Crossroad实例 `forest/1658144489/secret-wall-4005236258291771489` 的fadeTime=1，Tilemap世界原点(223,128.75)，白色、排序4。

新组件只写Tilemap颜色alpha，保持RGB，不持有/写入实体碰撞。采用PlayerController父级身份识别玩家子碰撞体，一次揭示状态锁存，不因多碰撞体/重复进入叠加速度。这保留原可见规则，但明确修正了旧脚本可重复启动多条协程、意外加速的行为，不宣称逐帧复刻旧缺陷。禁用组件/物体冻结并保留当前进度，重新启用续播；退出不会还原。场景重建恢复资产初始值，尚未加入S4存档业务。

通过 `Import-WindwardSecretWall.py` 导入/复用13份原Tile与2张原贴图及meta。19格的原Tile引用、精灵GUID/fileID、原单元坐标和Tilemap变换保留。没有用AABB替代触发范围；新TilemapCollider合入静态CompositeCollider，保持Outline/Trigger。原房间实体格与单向平台为独立对象，不随视觉消失。

[原引用核对](evidence/secret-original-bindings.txt)：19/19精灵子资源匹配；1个轮廓6个顶点。旧路径声明size=6，后续残存第6/7下标override不属于有效数组，不误读成8点。新轮廓与旧有效6点在0.001单位内一致。15份资产源/副本字节哈希通过。见 [迁移输入](../../Migration/Mountain/s3-secret-crossroad.json) 和 [验证清单](../../Migration/Mountain/s3-secret-validation.json)。本轮保留原Tile图像、颜色及排序，未宣称旧渲染管线材质与最终画面人工对照已完成。

## 实际验证

| 用例 | 最新通过证据 | 覆盖 |
| --- | --- | --- |
| secret-original-room | [060904](evidence/s3-mushroom-20261021-060904.txt) | 诊断起点(210,144)正式进入原房间，真实键盘先墙外起跳再墙跳，于(208.45,150.87)进入原触发轮廓；1秒淡至0，玩家仍落在实体地形 |
| secret-multicollider-lifecycle | [060732](evidence/s3-mushroom-20261021-060732.txt) | 两个诊断玩家子Collider同时进入，只揭示一次且alpha斜率为1/秒；禁用/销毁子Collider、退出不反向；暂停、组件/物体禁用及续播、再次进入 |
| secret-destroy-reload | [061043](evidence/s3-mushroom-20261021-061043.txt) | 非玩家真实触发不揭示；玩家子Collider触发后在淡出中销毁视觉对象，地形仍存活；正式离开再进入，初始alpha1、计数0 |

三项最新结果分别通过，不是单轮3/3全量重跑。060732还包含当时原房间路线失败，仅生命周期子项通过。所有通过报告含正式返回Main、自有风/玩家清理及输入恢复成功。场景测试验证所有名为Source的实体BoxCollider保持启用状态、位置、size和offset；隐藏墙Trigger淡出后仍启用且保持Trigger。销毁视觉对象也未销毁独立实体地形。

观察轨迹：[真实房间alpha/位置](evidence/s3-mushroom-20261021-060904-secret-room.tsv)、[多碰撞体/暂停生命周期](evidence/s3-mushroom-20261021-060732-secret-life.tsv)。这是渲染帧观察采样，含时间、alpha、揭示次数、位置和地面支撑；不冒充完整物理轨迹。目标120 FPS/fixedDt0.02；本组未单独记录平均实际FPS，不能据此签多帧率稳定性。

## 失败与修复

首次 [060551](evidence/s3-mushroom-20261021-060551.txt) 两项失败均保留：普通跳被原实体入口墙挡住，尚未接触隐藏墙；设置timeScale=0的当帧，Update仍可能读到先前deltaTime，使alpha推进一次。

产品修复：`Update` 显式检查`Time.timeScale<=0`，暂停当帧不推进。修正后060732生命周期通过。没有更改fadeTime或全局时间设置来放宽断言。

[060732](evidence/s3-mushroom-20261021-060732.txt) 原房间路线仍失败：过早向左贴墙，墙跳撞入口阶梯悬顶。改为先在墙外竖跳到Y147以上，再贴上层墙起跳；060904通过。未移动原地形或增加跳高。首次060551的房间等待尚无轨迹采样，后续补入连续观察，不能宣称首个失败有完整轨迹。

最终编译无Error，专项结束Console零Error/Warning；此前既有编译/规范警告不因此关闭。P06保护审计143份未涉及基线不变，123份旧蘑菇来源/10组媒体不变；113份蒲公英来源审计通过。

## 剩余范围

仅接入33个旧隐藏墙中的Crossroad这一实例。其余实例参数覆盖、原视觉层与材质人工观感、更多连续路线、保存/重载区域规则尚待实施。本轮原房间从诊断起点验证，未签原检查点到隐藏墙全程、贴纸拾取、S4死亡恢复或S7整关。P01/P04未绕过，手柄暂缓，S3未签收。


## 2026-10-21 其余实例候选接入（未签路线）

实际清点33个组件：26个零格子、7个有格子；其中1个有格子实例原本停用。新增全量导入器 `Tools/Import-WindwardSecretWalls.py` 与编辑器生成器 `WindwardSecretCollection.cs`。全部33个实例生成独立Prefab，已有资产不覆盖；30项素材依赖按GUID与字节内容校验并复制/复用，共296个格子。源文件均只读。逐格矩阵验证为单位矩阵，逐格颜色验证为白色；Tilemap整体颜色单独保留，停用的75565365实例保留棕色及alpha0.8784314。所有fadeTime均为1秒。

清单及参数：`Migration/Mountain/s3-secret-all.json`。实际Prefab绑定/生成轮廓：`evidence/secret-all-prefab-bindings.txt`。七个有内容实例均生成一个Outline Trigger，空实例保持零轮廓；这里cells字段来自GetUsedTilesCount，表示不同Tile资产数量，不能作为格子数。该检查尚未完成所有原Composite序列化路径逐点比对，不能宣称全部触发范围已验收。

蒲公英弹跳房间新增独立 `WindwardSecretDandelionBounce.unity` 及Config，保留已有74个静态碰撞盒与6株蒲公英，实例化原54格隐藏墙。其余Prefab尚未逐个放入对应原房间，未完成全部房间接入。

连续键盘用例secret-bounce-route的三次失败均保留：064645沿用诊断出生点不能稳定落地；改为原静态地面上184,77起点后，064846普通跳最高82.38，低于隐藏墙83.75下边界；065053左墙跳最高85.744，但右移被原阶梯实体侧面阻挡，未进入隐藏墙。没有更改实体、跳高或放宽通过断言。后续应继续阶梯墙跳/原蒲公英解法，当前路线不通过；不是产品隐藏墙逻辑缺陷已成立的证据。报告和后两轮TSV保留完整失败记录，首轮入口失败没有路线TSV。

编译Console检查0 Error。已有路口隐藏墙三项通过记录继续保留，不冒充新房间通过。S3仍未签收；P01/P04、S2听感与手柄状态不变。当前认可方案未改。


## 2026-10-21 继续接线与原触发轮廓审计

新增 `Tools/Build-WindwardSecretTriggerEvidence.py`，从只读Mountain原Composite组件和逐层override解析有效路径。逐层先应用最终数组大小，忽略超出有效数组的残留覆盖。CompositePaths的坐标是小写x/y浮点值；不与ColliderPaths大写X/Y的定点缓存混用。输出 `Migration/Mountain/s3-secret-original-paths.json`。

实际Unity生成结果见 `evidence/secret-all-original-path-comparison.txt`：6个启用且有内容的隐藏墙均为1条路径，点数与原缓存一致，所有生成点到原点的最近距离为0。停用75565365实例原缓存四点全部为0，按29格重建会生成六点，差异保留且Prefab仍停用；不得把此实例当作可激活的触发范围已通过。其他六个原有效轮廓已核对，空组件没有额外补内容。

新增 `WindwardSecretMushroomRoom.unity` 与对应Config，从已有普通方向蘑菇原地形候选复制，加入场景根有效30格隐藏墙及原停用29格实例，原位置与颜色保持。该候选仅完成编辑器接线，尚未签连续路线/正式入口运行验证。新增场景与Prefab均为独立候选；当前默认玩家方案未改变。

蒲公英房间继续失败证据：065426地面旗跳试走未到入口；065610、065838从原地面走向左侧蒲公英，实际在x179.92/y76.31接受弹射。这里与花中心178.75相差约1.17，按原partition0.6属于侧弹，不能当作竖直弹射。侧弹固定水平速度使过早反向输入不能立即改变路径，轨迹最高约77.66，尚未进入隐藏墙。保留报告及TSV；当前用例仍失败，未更改原partition、弹射或手感。下一步应从上方进入中心分区，或验证原侧弹接墙跳的连续解法，而不是反复把侧弹当竖直弹射调参。

本轮编译Console检查0 Error，113份蒲公英来源保护审计通过。尚未获得新的原房间路线PASS，不能将素材和接线结果计为S3完成。P01/P04不绕过，Mountain只读，手柄暂缓。


## 2026-10-21 蒲公英房间连续进入通过

本轮未修改Runtime、认可方案或原地形，只完善独立候选的键盘路线与断言。接受时记录原实例、位置及请求，避免将侧弹误称竖直弹射；输入根据当前位置与实际速度提前制动，全部通过合成键盘，不直接调用TryLaunch/TryEnter或Motor.Apply。

[071100专项报告](evidence/s3-mushroom-20261021-071100.txt) 1/1通过：从独立候选原地面测试起点184,77落稳后起跳，移动到原花178.75,77中央上方；在178.92,78.55接受原请求0,15；原空中挥旗后于181.50,82.86触及隐藏墙（玩家碰撞体与触发器相交，不能以玩家中心低于83.75判未进入）；一次永久淡出完成，挥旗GeneratedCount/SoundCount各1，最后落稳184.13,76.64。比较全部74个名为SourceDandelionRoomGrid的非Trigger原静态盒：位置、size、offset、enabled均未改变。

实测平均110.594 FPS，目标120，fixedDt约0.02，输入为合成键盘；不计实机键盘观感、听感或稳定120FPS验证。TSV `s3-mushroom-20261021-071100-secret-bounce.tsv` 是进入前的渲染帧观察，记录time/位置/速度/状态/alpha/弹射次数/按键，后续淡出与落地通过报告断言记录，不能称整段完整逐物理步轨迹。该测试不签原检查点到出口全程、贴纸拾取或S4恢复。

新增失败证据：[070535](evidence/s3-mushroom-20261021-070535.txt) 中央弹射成功但无挥旗，最高82.38未进入；[070932](evidence/s3-mushroom-20261021-070932.txt) 已触发且淡出完成，但原断言错误地把会移动的玩家BoxCollider纳入地形比较。修正为只比较74个原静态盒，保留数量断言防止空集合误通过，071100复测通过。没有调整碰撞几何绕过失败。

启动异常单独保存在 `evidence/secret-central-startup-failure.txt`：启动时GameLauncher无效/OnBootUpdate空引用，未产生报告，不计路线失败或通过。停止无效运行、确认编译稳定并重新加载已保存FrameworkScene后，正式测试运行恢复；未修改框架或PackageCache，启动异常根因仍未确认，不能宣称已修复框架。正常完成的071100报告含正式返回Main和输入设备清理成功。

保护审计：P06 147份保护文件中143份未涉及基线不变，4份既有允许变更；123份旧蘑菇来源及10组媒体不变；113份蒲公英来源不变。其余房间连续路线、人工视觉材质对照、P01/P04等仍待完成，S3不签收。


## 2026-10-21 普通方向蘑菇房间隐藏墙连续路线通过

本轮仅扩展Editor键盘验收和独立隐藏墙房间候选，未修改认可玩家方案或Runtime。发现独立候选从较早MushroomRoute复制而来，原蘑菇实例的P06尾段尚未持久接线：`_tail._enabled=false`，其余尾段数值为0。已备份修改前场景到`.utmp/secret-mushroom-before`，通过公开ConfigureTail设置已认可的LaunchTailSpec2D(120,120,20,true,5,60,true)，登记Prefab实例覆盖并保存该候选场景。修复前后序列化证据见[evidence/secret-mushroom-tail-binding.txt](evidence/secret-mushroom-tail-binding.txt)。没有批改其他旧白盒或玩家方案；此前依赖运行时ConfigureTail的测试通过也不代表这些旧白盒资产已完成永久迁移。

[071922专项报告](evidence/s3-mushroom-20261021-071922.txt) 1/1通过。正式入口使用认可WaveTrajectoryCandidate，从原地面测试起点33.5,27落稳后起跳，下降时在36.48,29.05触发原蘑菇；左移至约33.41,34.96顶点，向右挥旗锁定左向自动回弹，再继续向左，约27.52,35.04与有效隐藏墙触发范围相交。一次永久淡出完成后，明确向右退出墙侧/自有风作用位置，在原平台32.18,26.64落地。蘑菇接受与声音事件各1次，正式返回Main及输入、自有风清理成功。

75个SourceGridRow原静态盒全部纳入比较，位置、size、offset、enabled均不变。有效30格场景根隐藏墙和原停用29格实例同时存在；停用实例保留alpha0.8784314，整段没有激活或揭示。淡出仅影响视觉，未改变实体地形。

本轮实测平均107.403 FPS，目标120，fixedDt约0.02；合成键盘、真实物理触发，无直接Motor.Apply/TryLaunch/TryEnter。观察TSV见[evidence/s3-mushroom-20261021-071922-secret-mushroom.tsv](evidence/s3-mushroom-20261021-071922-secret-mushroom.tsv)：等待阶段按渲染帧记录位置/速度/状态/alpha/接受数；显式60ms松键及1200ms淡出等待不逐帧采样，不称全段逐物理步轨迹，也不计稳定120FPS或实机键盘/听感通过。

失败证据保留：[071520](evidence/s3-mushroom-20261021-071520.txt) 单蘑菇最高34.96，缺少后续挥旗，向左掉出房间；[071723](evidence/s3-mushroom-20261021-071723.txt) 已揭示且实体/停用实例检查通过，但松键后停留墙侧，自有风仍在作用，自动落地等待超时。最终补明确键盘返回原平台，而非移动地形、改风公式或删除断言，071922通过。

当前已通过的隐藏墙原房间局部路线包括Crossroad、Dandelion Bounce、此普通蘑菇房间。其余Flying Mantis、Rest、Travel with Mantis仍待对应原房间接线/路线，其中载具相关不能绕过P01/P04。全部33实例Prefab候选不等于全部房间已完成。未签S4/S7/S8、原检查点到完整出口、贴纸拾取和保存。S3仍未签收，手柄暂缓。


## 2026-10-21 Rest原房间候选与键盘专项通过

新增Tools/Build-WindwardSecretRestRoom.py，从room-reconstruction-catalog校验源数据SHA后烘焙原447个实体格为58个横向合并盒；保留6个RuleTile生成的platform_5支撑，不能因其来源图层标为visual-only而遗漏。来源及坐标见Migration/Mountain/s3-secret-rest-room.json。新Editor工具WindwardSecretRest.cs创建独立WindwardSecretRest.unity与Config，并接入原88格隐藏墙。已有候选保护不覆盖。场景当前只重建实体、单向支撑与隐藏墙视觉，未完整迁移其他背景装饰或检查点逻辑；原房间名称Rest不等于产品安全区，未赋安全区规则。

6个单向支撑原位置：205.5/206.5/207.5/208.5,95.25和228.5/229.5,112.25；Box尺寸1x0.3、offset0,0.35；layer0、非Trigger、usedByEffector，单向surfaceArc179.5、colliderMask全层、grouping=false、sideArc1、无sideFriction/sideBounce。候选保持这些数值，不复制旧ProjectSettings或改碰撞矩阵。

| 本轮子项 | 证据 | 结果与范围 |
| --- | --- | --- |
| secret-rest-route | [072516](evidence/s3-mushroom-20261021-072516.txt) | 1/1PASS。正式入口从原左侧地面测试起点224,102落稳，普通跳在226.55,105.10触发隐藏墙，1秒淡出一次，落稳227.13,104.64；58实体盒+6支撑的数量/位置/尺寸/偏移/启用状态保持；无替代风场。平均实际106.458FPS，目标120 |
| secret-rest-oneway | [072731](evidence/s3-mushroom-20261021-072731.txt) | 1/1PASS。正式入口指定独立诊断出生点228.5,111.2，先落在原实体顶面109.75，普通跳向上穿过原上方平台，下降落在原顶面约112.75（实测feet112.765），平台仍启用。平均实际111.020FPS，目标120 |

两项分别运行通过，非单轮2/2。fixedDt约0.02，合成键盘，无播放后Motor.Apply或直接调用弹射/触发入口。oneway专项只实际穿越上方228.5处的一个平台；其余5个平台本轮通过配置与几何核对，未宣称全部真实穿越。两个报告均含正式返回Main、自有风和输入设备清理完成。观察TSV分别为s3-mushroom-20261021-072516-secret-rest.tsv与s3-mushroom-20261021-072731-secret-rest-oneway.tsv；等待阶段渲染采样，淡出1200ms不逐帧记录，不是全段逐物理步轨迹。

构建时首次scripts-only刷新未导入新增cs，出现调度器找不到方法；全量资产刷新后修正了PlatformEffector2D.colliderMask实际为int、不能访问.value的编译错误。修正后编译Console 0 Error，再创建/运行候选。没有运行失败用例被删改为通过；编译错误与修复在此留档，不算产品路线失败。未改Runtime、当前认可手感、Mountain或框架仓库。

隐藏墙已有Crossroad、蒲公英、普通蘑菇、Rest四个原房间局部键盘结果。Flying Mantis及Travel with Mantis仍待房间接线/路线；涉及载具的完整原解法继续受P01/P04约束。其余实体/机关、原检查点到出口完整链、贴纸和保存、人工视觉听感、手柄仍未代签。S3仍未签收。


## 2026-10-21 两个Mantis隐藏墙静态局部入口通过（完整载具路线未验收）

实际包仍为Ember0.20.5。新增Tools/Build-WindwardSecretMantisRooms.py及Editor/WindwardSecretMantis.cs，独立创建WindwardSecretMantis237546509和WindwardSecretMantis1128353692场景/Config。来源所有map SHA核对，实体格按原worldGridQuad合并，不复制Mountain工程或ProjectSettings。Flying Mantis：原393实体格→66盒，40格隐藏墙，另保留原Platform图层生成的2个单向平台140.5/141.5,82.25。Travel with Mantis：368实体格→64盒，36格隐藏墙，无生成平台。候选只含静态地形、原生成支撑与隐藏墙，未加入载具、风驱机关、蘑菇/塌陷平台组合、检查点或贴纸业务；具体excludedObjectIds保存在两个Migration JSON内。未增替代载具或支撑。

首次静态净空检查拒绝Travel左侧193.5,145起点（位于原实体墙内），构建中止，未运行或放宽检查；改选原右侧狭口台面202.5,146.2，Flying使用左侧原台面151,91。两者都是独立局部测试入口，不是从原检查点抵达的证明。完整原载具解法继续受P01/P04约束。

[073332同轮专项](evidence/s3-mushroom-20261021-073332.txt) 2/2PASS：

- secret-mantis-flying-local：从左台面向右，152.68,90.64真实触发，1秒永久淡出一次，落稳153.14,90.64；全部66实体盒和2原生成支撑几何/启用状态保持。平均实际100.994FPS。
- secret-mantis-travel-local：从右狭口向左，201.42,145.64真实触发，1秒永久淡出一次，落稳200.96,145.64；全部64实体盒几何/启用状态保持。平均实际76.193FPS。

两者无自有风生成、无直接TryEnter/Motor.Apply，合成键盘，目标120FPS/fixedDt约0.02。不得将目标120写成稳定实测。报告含正式返回Main、会话及输入清理。TSV以secret-mantis-237546509、secret-mantis-1128353692结尾，为等待阶段的渲染观察；1200ms淡出等待未逐帧采样，不称全物理轨迹。

退出Play后重新读取保存资产，逐个比较所有源静态Box的位置/size/offset/enabled/Trigger，以及40/36个原Tile格引用与原世界origin，全部匹配；证据见[evidence/secret-mantis-saved-assets.txt](evidence/secret-mantis-saved-assets.txt)。视觉材质人工对照仍未代签。

本轮全量刷新后MCP服务短暂断开（HTTP127.0.0.1:8080，Unity有3条WebSocket连接失败），重选Windward实例后恢复；确认新增方法已编译且非Play后才生成场景并开始专项。该断线不是产品路线失败；未要求重开工程或修改框架。

至此6个启用且有内容的隐藏墙均已在独立原地形候选接线，并拥有各自局部键盘证据（分批运行，非同轮6/6整组回归）。26个空实例仅保留候选与清单，不虚构视觉/触发内容；1个原停用有内容实例仍在普通蘑菇候选保持停用。当前范围不包括原检查点到完整出口、载具原解法、贴纸与保存、全场景美术或人工听感。S3仍未签收，P01/P04未绕过，Mountain只读，手柄暂缓。
