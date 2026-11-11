# Travel人工反馈：不可见支撑与镜头房框（2026-11-09）

用户截图并说明角色悬空，同时指出应为单屏房、镜头不应越过玩法边界。核对时用户已退出Play，未重启试玩、未移动角色、未改源场景/布局/JSON。

## 已复现的不可见载具问题

源场景载具 `forest/1682250494/wind-machine-7338410049439587099` 位于 (202.75,143.25)，实体承载体与上踏面均存在；SpriteRenderer启用、alpha=1、引用螳螂原图，但排序层仍为Default/order0。项目排序表中Default在WW_Backdrop/WW_Background/WW_TerrainDecor之前，会被这些图层遮挡。

只读预览场景内做A/B：原排序看不到载具；仅将预览副本的SpriteRenderer改至WW_WorldObjects/order0，螳螂即正常出现。未改碰撞/位置/动画，未保存源场景。这直接复现了“载具图像消失、承载碰撞仍在”的问题，可造成用户截图的悬空支撑现象。用户已退出，不能冒充取得了截图当时的实际Support接触引用。

- `travel-carrier-sort-before-20261109.png`
- `travel-carrier-sort-preview-corrected-20261109.png`（仅诊断预览，未落盘修改源场景）

初步列出的 OriginalWalkingHeight_Right_2/_3 及 RetainedPhysics 对象经补充检查均为inactive，虽然组件enabled=true，实际不参与碰撞；不能将它们当成这次有效隐藏踏面。残留CompositeCollider路径数为0。证据：travel-effective-collider-audit-20261109.json。第一份Box清单未筛active，不可只看enabled判实际生效。

## 镜头配置与玩法取景不一致

当前正式RoomDefinition、PortGridSize、AuthoringSize及CameraPolicy均为1×2，ConnectionBoundary=(170.5,125.5,42,48)。这不是当前按1×1运行时仍任意跟随，而是登记尺寸已经1×2；Policy按size.y>1启用纵向跟随。

历史K-review/方案A保留过完整42×48连接框，用于21/22与过渡房摆放、不重叠及实体口对应。但老项目静态图集 `forest/1128353692` 的原相机取景为(162.75,130,41,22)，全部内容范围44×27。原单屏玩法参考与当前完整连接框不是同一范围，不能仅因完整连接框是1×2就当玩法应纵向滚动。

WindwardRoomCameraPolicy.Configure直接取ConnectionBoundary，Finalize又以该框约束取景。16:9时视口42×23.625，当前允许镜头中心Y约137.3125–161.6875，因此可以合法地在“连接框内”看到很多玩法区外空间。代码中有RawPosition/PositionCorrection最终约束，当前静态证据不证明它真的越过登记的42×48框；更直接的问题是把扩大的连接框用作玩法镜头边界。

## 具体修复方向，尚未应用

1. 载具使用现有WW_WorldObjects机关排序层，确保站立/移动/回归动画期间图像与承载体一致。不以删除实体承载体解决不可见问题。
2. 以原图和设计确认Travel单屏取景，镜头固定在该玩法窗口；长房也应使用有效玩法取景边界并在平滑/震动后约束整个视口。
3. 连接框、房型与镜头框分别核对。不要直接把已接线1×2改成1×1导致Right/3等稳定接口失效，也不以移动地形来遮掩镜头配置问题。
4. 修复后以真实按键核对载具承载显示、跳离/回归、上下极限镜头、有效玩法边界；未执行此回归前仍保持待修/未通过。

本轮输出只有诊断证据及文档。没有声称已修复源场景或已完成试玩复测。

已由 travel-single-screen-camera-carrier-fix-20261109.md 完成修复；上文未应用状态为历史诊断。
