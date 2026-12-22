# 风径 C1 森林支房 · 2026-12-21
用户已试玩认可 B8。Windward main 8df7aa24，Unity 6000.5.4f1，Ember 0.35.2，platformer-2d 0.14.10。按包内 ai-workflow.md 中型执行，/root 调度 c1_impl 实施与 c1_verify 独验。候选白盒，手感待试玩。

|主房金台|入口|贴纸|
|---|---|---|
|F1|E 断枝|4|
|F3|E 回头菇|6|
|F5|S 树洞，W 花墙|7、8|
|F7|E 远渡|近岸 1、远岸 11|

Enter 继续主线。支房 Esc 随时返回。E 空手返回，取物后 E 进入返廊，向右走或再按 E 回到原岔口。贴纸限本次 Play，远渡近岸存点限本次进房重试。远渡用原螳螂，F7 保持风舟。

## F8 试玩建议
拉大平台间距，考虑横向长房。按[现行规范](../../implementation/current-workflows.md)和[整数网格](../../implementation/integer-grid-v6-20261102.md)，[房间数据](../../Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/data/rooms.json) 中 EndOfForest 使用 [2,1]，对应[网页校验](../../Tools/RoomTerrainLabMiaoda/client/src/pages/terrain-studio/legacy/shape.mjs)的宽×高顺序。横向两屏外框 84×24、核心 82×21，竖向 [1,2] 外框 42×48。按截图左右跨度暂记横向，后续需复测滑翔距离、穿环时机和镜头跟随。本批保留已认可的 F8。

[实施记录](implementation.md) · [独立验收](acceptance.md)。证据路径相对项目本机 .utmp/ember-task-archives/20261221-windpath-c1/evidence.zip。
SHA-256 7348563CE349CF8B31E56FB7CCE59AABAF70319EBD46A253E2E4244AB205B405
