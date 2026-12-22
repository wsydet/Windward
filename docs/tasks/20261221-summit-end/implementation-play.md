# 01 crestplay · 20261221-summit-end 实施自检
Windward main 8df7aa24，Unity 6000.5.4f1 @b79fd5655be1b8df，平台模板 0.14.10。原有 dirty 保留，play-before/ 为修改前工作区副本。编辑器接手时已停 Play，guard 返回空。未动场景、真实存档、框架包或旧候选。
- 接口见 interface.md。WindpathSummit.cs、.Ridge.cs、.Crest.cs 和新 meta。S6 金岸提示下一房，S7 按候选 x14.5 收伞，S8 四平台需实际支撑连续两步提交，朝左挥风吹中轮才开喷，穿环前左上冲，环后左水平冲、左壁真蹬，井肩落定换雪菇，顶台真弹后提交。S9 离开中央再按下方向键开盖，S10 x24 旗杆或 x39 右侧结算。R 环境死亡，走正式恢复。共用同一玩家的输入仲裁、箭头、资源显示和底栏抑制。
- WindpathPilot.cs / WindwardFlowModule.cs 新增 FreshS7、LaunchS7(token)，只沿用现有隔离入口播种四个已解锁事件。WindwardCompletion.cs 保存独立拾取 ID 和贴纸编号数组。首登沿用 WindwardCompletion.Prepare，以 lastCompleted.runId 匹配本轮锁定，未设置 completedRunId（原逻辑会恢复不可游玩的终幕），继续走正式 SaveAsync 和 Continue 检查点，回访后当前轮统计继续而首登不变。UI 由既有编辑器 OnGUI 显示，未制作新终幕页面。
- 首批 Unity MCP ExecuteCode 普通 AssetDatabase.Refresh() + RequestScriptCompilation()，MVID 7e01af5a-c30d-4610-8e34-125f8edfeb30 → fc70e964-7395-4c57-bd12-9f564d6845e5，首次查询重载期间失败，按规范间隔恢复一次，shoulder 已加载，编译更新和 Play false，Console error 0，有既存菜单根警告。实际导入次数未知。
- 本阶段无场景行为验证，待 02 制作后 03 独验。重点核实峰井层间掉落、穿环冲刺时机、雪菇发射、返程通路、顶口过门、S9 单层木台和回访持久。
- 二批更改贴纸编号和木台按下沿后同样主动请求刷新编译，MVID fc70e964-7395-4c57-bd12-9f564d6845e5 → 20ef7f94-1e2b-4db5-8b5f-de98f343aaed，stickerTypes 已加载，isCompiling/isUpdating/isPlaying 全 false，随后 Console error 0。交回编辑器。

## 01 AC2 增补 · S10 成绩面板
替换上述单行结算文字。WindpathSummit.cs 的 OnGUI 在编辑器条件编译区外先调用 WindpathSummit.Crest.cs 的 DrawAscent，按当前房间身份和冻结记录绘制顶部独立面板，不暂停、不接管输入。显示首登挑战用时、死亡、贴纸数/11 与编号及左行回访提示。面板尺寸受屏幕宽高双向约束，编号行按实测文字宽度缩字。保存中、失败和重试状态归属 Flow 当前 RunId，跨房保留，失败不显示成功。
增补前 guard 空、编辑态。MCP 普通 Refresh + RequestScriptCompilation，MVID 20ef7f94-1e2b-4db5-8b5f-de98f343aaed → 4c889173-b11e-4db5-bc76-22d898fa6bab，DrawAscent 反射已加载，编译/更新/Play 全 false，Console error 0。画面、长列表、续读与重复触发实测待 03，未构建。

## C03-01 第一次返工
guard 空。WindwardRoomCameraPolicy 仅 WindpathPilot.Active 且 1×2 且声明 windpath.s8 的房间调整视界 Y 下限，保留原顶界及平滑，16:9 时首屏 12.1875。MCP 直接调用 Constrain 取调整后 yMin=.375 的矩形，目标 2/18/47 输出 12.1875/18.0000/36.1875。未改场景和物理。横向插值步幅仍由原正式切镜控制。
WindpathSummit.Crest.cs 按 000339285 实测，蓝箭头 x23.7，x21.3 切到再展提示，速度10时留约0.24秒。000448535 中墙跳成功开台，x978.515 接壁 y15.73555，下滑到 15.08555 后蹬跳最高 18.86156（落台中心应约18.89），建议缩短 A_@0.6 到 0.54 左右、A@0.1 到 0.04，落稳后再跳。提示改碰墙前松跳、贴墙即蹬。
MCP 普通 Refresh + RequestScriptCompilation，MVID 4c889173-b11e-4db5-bc76-22d898fa6bab → 9d34f16c-1f96-48af-b5a5-65fba302f120，_alignWellEntry 已加载，编译/更新/Play false，Console error 0。交独验复走。

## C03-02 01 R3 2026-12-22
编辑态 guard 空。只对 S8 的整身 Top 出口，WindpathSummit.Crest.BuildCrest 调用 WindwardRoomPortal.RequireRaisedLanding。原 Content.unity Top/2 锚点 (987,48)、4×1 触发器、无缩放、x985~989 整身门洞，原 Y47.5~48.5 不含木台面。运行时把 BoxCollider2D.offset 抬高 ProtectionBottom=2，Y49.5~50.5，锚点、门洞、能力门大小位置和整身检查不变，脚底至少到 y50 才交正式 Cross。金踏板 y46.15 长跳预期脚底峰值 50.366，在检测范围内。短跳不足继续留在 S8，返程 S9 原底门不变。按 y41、43.4、46.15 和 x21 居中分步提示。未改场景资产和动作。
MCP 普通 Refresh + RequestScriptCompilation，MVID 9d34f16c-1f96-48af-b5a5-65fba302f120 → 105d327f-4c05-46fe-ab42-e5645c9012f5，RequireRaisedLanding 已加载，编译/更新/Play false，Console error 0。触发器范围为静态核对，短跳留井、普通长跳和反向通行待 03 实走。

## C03-03/04 01 R4
guard 空、编辑态。WindpathSummit.Crest.cs 的 S8 gate 仅本房、非返程且 Bank<4 时启用，离开即停。R3 的 002257112 x988.48 y50.88999 正好在右实体地板 x989 侧边，木板与实体顶面均 y50；002534148 y50.89 则正常通过。推断等高接缝碰撞，S9 木台仅碰撞偏移 +.015（项目 contactOffset .01，出生中心 50.91），不改外框和门洞。顶口箭头移至左侧，WindpathSummit.cs 顶台正反向提示移至画面距顶 60%。
MCP 普通 Refresh + RequestScriptCompilation，MVID 105d327f-4c05-46fe-ab42-e5645c9012f5 → 31901cf2-aecb-47a5-9c4f-5d44393bcdbf，编译/更新/Play false，Console error 0。读档下穿、中央右走、上行和提示截图待复验。
