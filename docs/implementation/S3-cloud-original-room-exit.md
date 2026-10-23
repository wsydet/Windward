# 云原房间出口及相邻落地候选

2026-10-22，Ember 0.21.1 / platformer-2d 0.11.0；不重复部署。保持 WindwardWaveTrajectoryCandidate。

## 几何来源

原云房间 summit/519855983（LevelChip-Follow Cloud，父级世界位置160,37）右侧，与 summit/116232857（LevelChip-Jump to other side，父级世界位置200,46）在 X=180 接续。两侧实际实心Tilemap数组的接缝地面顶面均为Y=40.75。相邻房间22个原始静态碰撞盒全部保留世界坐标，无新增生成支撑。来源、父级变换、源文件hash与盒数组见 Migration/Mountain/s3-cloud-room-exit-extension.json。

该出口指物理房间通路，不将相机区域视为安全区，不代表S4转场、全关出口或完整关卡验收。新增路线目标落点约182.5,41.64，在后续机关之前；相邻房间其它机关尚不计入本候选。

## 独立接入

PrepareCloudRoomExit 通过 AssetDatabase.CopyAsset 创建 WindwardCloudRoomExit 场景与配置，修正配置_scene为独立场景名；已有候选不覆盖。原云房间地形、载具、塌陷平台和占位层保持原样，仅追加相邻原地形，使用占位美术。正式配置及原通过场景不修改。

新增过滤器 product-cloud-room-exit：原检查点→登云→真实键盘向右挥旗/旗跳→原墙跳→再登云→原塌陷平台→上层地形→原出口台阶→X180接缝→相邻原碰撞体稳定落地8物理步。前段是新增组合的必要连续前缀，不重跑独立窗口扫描。要求同一次玩家会话，不进行中途改位、复活或注入风。

## 验证状态

首次编译失败CS0619：Unity 6000.5.4f1禁用GetInstanceID，已将观察器身份记录改为GetEntityId。失败保存在 evidence/cloud-exit-first-compile-20261022.txt。运行结果尚待记录，不把静态候选算运行通过。

P04-D01最终提交速度偏差与实际位移仍是独立缺口；此路线不含机关弹射乘员下降，不代替该验收。S2听感待确认，手柄暂缓，P01/P04及S3不签收。Mountain只读，无Git提交。

## 新增连续路线运行通过

原始报告 evidence/s3-carrier-probe-20261022-025009.txt：product-cloud-room-exit 1/1通过，0失败，CLEANUP COMPLETE=True。完整同前缀 cloud-window-board-flagjump-h8-wall-chain-checkpoint-collapse-upper-room-exit.tsv 保留逐物理步轨迹。目标120，实际平均FPS69.061，fixedDelta约0.02，synthetic-keyboard，不宣称稳定120或实机键盘人工验收。

同一会话从142,31原检查点，经已通过链路进入175.35,40.64上层地形，原出口台阶落点177.67,41.64；实际跨X180时位置180.11,45.49；最终落点182.25,41.64，实际接触SourceCloudExitAdjacentGrid-5，连续8步落地通过。没有中途重置玩家、人工风、Motor改位或跳过前段。

候选创建时新增占位Sprite的Sliced模式产生Full Rect错误，失败保留在 cloud-exit-first-compile-20261022.txt。运行完成并清理后，将22个新增显示器改为子对象Simple模式按原碰撞尺寸缩放，共享Sprite导入参数与碰撞体均未修改；该显示修复另做静态核对，不重复已通过的物理路线。

最终核对：显示修复后编译完成，Windward编辑器Play=False、compiling=False、资源更新与重载均结束，Console错误0；新构建入口已加载。静态核对22个原碰撞根均保留、根Sliced渲染器已移除，改用Simple子显示器，见evidence/cloud-exit-visual-static-check-20261022.json。显示修复后未重复运行已通过物理路线，未进行截图或人工观感确认。
