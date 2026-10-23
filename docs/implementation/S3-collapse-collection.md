# 原塌陷平台实例候选与后续房间路线

2026-10-21。Unity 6000.5.4f1 / Ember 0.20.5 / platformer-2d 0.10.0。当前手感沿用WindwardWaveTrajectoryCandidate。S3未签收，P01/P04未关闭。

## 17实例完整静态接线

`Build-WindwardCollapseCollection.py`只读原场景/Prefab及嵌套覆盖，解析森林14、山顶3个实例的世界位置、尺寸、启用状态、塌陷/恢复参数、原逐格音量/音高/clip。结果位于[源数据](../../Migration/Mountain/s3-collapse-collection.json)。17项均为原40/60秒、120/60秒和允许恢复；宽度含2、3、7三类。未把载具复位或S4保存业务加入该数据。

正式CollapsingPlatform2D生成17个独立`Assets/Game/Development/Windward/CollapseSources/*.prefab`。按源宽度配置实体和探头，按逐格来源绑定原动画、图片和声音；原无AudioSource的四格使用禁用空clip适配器。已有场景/旧候选不批量替换；已有目标Prefab不覆盖。

[保存后17/17核对](evidence/collapse-collection-saved-audit.txt)检查实际Prefab位置、尺寸、StableId、激活/组件启用、恢复设置、时长、占位层、各原图/Animator非空、每格声音GUID/音量/音高/启用。仅此静态核对不等于17实例运行验收。

## 断裂道路：三块平台连续键盘

新独立`WindwardCollapseBrokenRoad.unity`/Config保留原293实体格合并后的74Box、2个原RuleTile生成单向平台，实例为forest/510565179、1550652704、1517040715414756448，世界位置分别(35,2.25)、(48.5,1.25)、(41.5,4.25)。原空隐藏墙、检查点/贴纸业务没有在此候选接入，不替代完整区域重建。

预检首次因一格forest9_0美术Tile混入碰撞层而停止；核对实际导入Sprite物理轮廓为1×1方形后才允许该特例，见[失败与核对记录](evidence/collapse-collection-preflight.txt)。原格子位置未改。两个生成平台的格子矩阵也检查为单位矩阵。

[081301报告](evidence/s3-mushroom-20261021-081301.txt)1/1通过：从左侧原地形(29,1.64)起，连续普通跳落于(34.66,3.64)、(40.76,5.64)、(48.51,2.64)，抵达右侧原地形(55.13,1.64)。三块均真实站立、离开塌陷、恢复，原声音各一次；静态碰撞不消失。实际平均97.253FPS，目标120。

## 无平台跳跃：双平台与蒲公英组合

新增独立`WindwardCollapsePlatformless.unity`/Config，复制既有原房间候选，保持40Box和两株原蒲公英，添加forest/1055567370、89930769两块3格平台于(266.5,147.25)、(274.5,147.25)。使用原逐格声音与相同正式占位层。

[081511报告](evidence/s3-mushroom-20261021-081511.txt)同轮2/2通过：

- `collapse-platformless-chain`：原下方地形起点(264,145.64)，连续键盘跳到(266.46,148.64)、(273.70,148.64)，落至右侧(277.22,145.64)；两块恢复、各一次原声音事件。实际109.155FPS。
- `collapse-platformless-flower-wave`：新平台共存时，原两株蒲公英各触发一次中央弹射，恢复首次直墙跳资格后实际墙跳、落于原上方台阶，接普通起跳及空中挥旗生成一次有效自有风/声音；无重复蒲公英弹射。实际111.963FPS。

这两条是同房间不同高度的局部路线，不宣称一个连续动作串联所有平台与蒲公英。

本轮运行用例1/1与2/2分别执行，均首次通过；不是同轮3/3。全部为Input System合成键盘、固定步约0.02、正式入口设定原局部地形起点，无途中Motor放置。三平台/双平台TSV覆盖逐跳等待阶段固定步采样；进场、按键释放60ms与等待统一恢复等间隙没有连续轨迹，不宣称全程无遗漏录像。源失败与历史失败均保留。

## 实例完成范围

后续进展见[剩余八平台原房间](S3-collapse-remaining-rooms.md)；下面九实例/八待办为本轮早先快照，不覆盖后续运行报告。机器可读覆盖表随已通过的具体用例更新。

[机器可读覆盖](../../Migration/Mountain/s3-collapse-instance-coverage.json)明确区分：

- 17/17独立Prefab保存参数与声音核对。
- 本轮新集合中5个Prefab已在两张原房间里实际运行。
- 加上此前Crossroad两块、Flying Mantis一块、Dandelion Bounce一块，9/17原实例已有局部路线证据。此前四块使用其已有候选，本次新集合的对应副本没有自动继承运行签收。
- 仍有8个原实例待房间运行：Bounce the other way一块、Sticker behind两块、Between Wall and Dandelion一块、Stand on Mantis一块、山顶三个房间各一块。涉及载具的完整路线继续受P01/P04约束。

后续继续8实例的独立房间接线及可独立原路线，不能用Prefab核对代签。人工听感/表现、完整关卡解法、S4死亡检查点/存档、实机手柄和Windows构建仍未验证。编译后Console无Error。123份旧蘑菇来源/10组媒体、113份蒲公英来源审计一致；这些审计不是全项目全量运行测试。Mountain只读，未提交、推送或发布。
