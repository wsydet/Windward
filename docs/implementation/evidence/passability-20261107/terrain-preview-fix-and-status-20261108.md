# 2026-11-08 预览地形显示修复、网页状态与关卡验收进度

## 本轮修复与验证

新增 Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardTerrainPreviewLifecycle.cs。关闭隔离PreviewScene不触发普通sceneClosed事件，但会触发合并后的hierarchyChanged通知；项目编辑器处理在该通知后排队一次规则Tilemap显示刷新，等待编译/导入完成，不每帧扫描、不修改包缓存、不重铺Tile、不保存场景。不能只在Sprite已为空时刷新，因为Play内旧Sprite可能仍在延迟销毁队列中。

通过Unity MCP主动请求编译并确认新类型加载，Assembly-CSharp-Editor MVID a37f077d-9573-41c2-804f-1fea11ba1e8d，非编译/非更新，Console0错误。原Play15已为编译结束；其正式成果归档保留，随后单独启动隔离视觉测试，无旧档导入。测试不计入实际能力/事件门禁的逐关通行证据。

- 第一轮：打开/关闭Top同源预览→无手动刷新→继续试玩0.5秒；MoveWithCloud、WallAndJump、Top、NearTop、VeryClose五房视觉均无空Sprite。
- 第二轮：额外加载的三个房间被正常驻留缓存卸载，只剩两房，证据保留但不算三个目标房通过。最初布局摘要还包含物理组件首帧初始化变化，不能算作刷新修改布局。
- 第三轮：只在隔离测试实例把驻留延长至1200秒/容量10，稳定后取基线，分别打开/关闭Top、NearTop、VeryClose预览→继续试玩0.5秒。五房仍加载且空Sprite均0：162、279、298、352、1788格。测试脚本未调用RefreshAllTiles。前后逐格Tile引用、变换、颜色、碰撞类型及Tilemap碰撞组件摘要完全相同，SHA256 2c65e6868ae6f722af759e42f92f4c942de11098adaa3cbc335bbbf3dbbac789。
- 本轮回归未覆盖所有32房或独立构建；本次针对性覆盖预览关闭/继续Play的已复现缺陷。

10个山顶原Scene和Room指纹保持；设计JSON未修改，网页冻结rooms.json仍为c2fd030030e1ff74b6df61370b0a883ab33b53e671c4dd422170a83be1669165。正式场景/布局、原Legacy和正式路线未改。临时驻留设置随测试结束丢弃。

证据目录：[terrain-preview-regression-20261108](terrain-preview-regression-20261108/)。最初失败与不充分的第二轮证据均保留，不改写为成功。

## 当前会话与成果保护

视觉测试已结束，Unity现在Edit状态，无活动试玩，不再是Top暂停会话。最新状态见current-state.json。此前Top主线成果归档earned-after-summit-main-route-validation-15.json和.utmp/passability-20261107/earned-after-summit-main-route-validation-15.bin未覆盖：1828字节，SHA256 c84fa517117ca86ead7499cfc768dd18bbc8d4c48df6a077988f4812f871a41e，同Run e0eb80d3608d45d69eb8e62eebe3c535，累计死亡61、六枚贴纸各一。测试使用独立存储4f0ec364e1e24414a8bf195e3cb42544，与成果归档隔离。后续继续前先查实际状态，不照旧文档假定仍处于Play15。

## 网页预览

用户本轮已确认“可以显示了”。现有线上入口 https://h5x3dy9zwd.feishuapp.com/app/app_17hb7jtcyk3 返回HTTP200；用本机既有windward-miaoda用户授权（正常Windows凭据访问）只读查询应用成功。沙箱内token_missing不能判为用户授权失效。浏览器UI读取因应用授权等待超时未完成，不能据此声称画布已由代理逐项核验。

当前不再有用户报告的预览阻断；未确定先前短暂失败的具体根因，未修改网页、重发版、重新登录或调整权限。最新发布仍沿用此前批次，本轮Unity视觉修复不涉及网页产物。

## 可通关性与联通性验收进度

全项目尚未完成完整验收；蓝图静态存在连线不等于所有出口双向实测通过。

| 范围 | 已验证范围 | 未收口 |
|---|---|---|
| 序章4房 | 已有静态采用/保存核对 | room-results.json仍为实际试玩pending，不能计为正式通关通过 |
| 森林18房 | 已有多段真实能力/事件主线、指定接口与机制通行；六枚贴纸收集保存证据。MushroomForest Top/0最终scale1到达、左缝回落、单向上穿及与StandOnMantis Bottom/0双向已通过 | FirstStep仍属局部记录，LonelySticker待验；FlyingMantis Top/3→LonelySticker Bottom/1未通过；若干高贴纸、辅助路线、必要反向接口未补齐 |
| FallingMantisApproach连接房 | 双向通行已有实测通过 | 不能因此推导森林其他连接全部通过 |
| 山顶隔离FW候选10房 | 十房主线与九条前向连接真实按键通过，Top原出口可到达稳定落地 | 全部反向/辅助路线未全验；候选通过不等于原Legacy正式采用或正式路线通过 |
| 正式整章/结局 | 原路线保留 | 候选未绑定正式路线，Top canonicalEndingAccepted=0；全流程章际推进、正式结局、端到端保存续玩未收口 |

本轮视觉回归没有增加可通关性完成数量；需继续按room-results.json、summit-fw-candidate-results.json逐项补证，不能宣布全32房及所有连接验收完成。

停止视觉测试时，框架首次编辑现场恢复过早，记录 This cannot be used during play mode。确认编辑器完全退出Play后，重执行既有TryRestore清理路径成功，trialActive=false、LastError=null；原始错误保留在terrain-preview-regression-20261108/edit-restore.json。未修改此框架流程。
