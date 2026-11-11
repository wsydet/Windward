> **后续用户修正：网页不再保存或恢复浏览器草稿。以Unity已采用副本为唯一持久基准，页面内临时编辑、导出JSON写回Unity并更新副本后再回读。下文localStorage备份描述仅保留历史，不再是当前行为。旧缓存/备份未清理。本轮修复未修改Unity资产。**

# 序章四关反馈修正与本机网页续编（2026-11-03）

用户明确授权：背景覆盖当前42格视野；第一张图B两组木平台碰撞修正；四关死亡区放最底一行并透明显示；四关门双向；本地保存可继续编辑JSON；D贴纸回原位置；全部规范和验证完成后再复刻旧项目后处理。用户确认C能通过，之前失败原因是错误的高死亡区。此用户人工结论覆盖上轮“C未通过”的待定状态，仍不代替最后统一验收；历史失败轨迹保留。

## Unity完成项

- 共享WindwardRoomPresentation在原背景跟随驱动内按实际相机视界等比cover，不增加驱动，不改贴图。原40×22.5背景运行时等比1.05到42×23.625；相机视野/宽高比变化随LateUpdate更新，End恢复原Scale。背景技能guard通过。
- B四个原生spawn的木板图形顶Y=-11，而旧Box顶Y=-11.5，实际低0.5格；只将四个原对象上移0.5格。Box尺寸1×0.3、offset、Effector完整参数、原Tile/cell/身份引用保持。不是重铺平台或改普通实墙。
- A/B死亡区世界Y[-20,-19]，C/D[-13,-12]，均全宽42×1，网页本地矩形[0,23,42,1]。A/B/C保留原Trap身份和伤害10000、间隔0.5等参数；D原无独立死亡区，克隆同型原生Trap，独立stableId wwr-prologue-51717eda4b6b2efa/fall-bottom-row。原高位置不再有隐形死亡。
- A/B连续宽口仍各一个Opening，世界Y[-11,3]、X20；B/C和C/D接缝X62/X104、Y[-4,3]。原三条边改bidirectional=true，四关已声明端口均entrance/exit=true。不新建连接、不采用D与森林的正式章节返程路线。
- D贴纸严格恢复原正式目录记录(131,6.75,0)，仍PickupId prologue-sticker-13/type13。候选目录同步位置，正式Content.asset SHA保持。

没有移动用户地形或重建机关，没有恢复白墙/裁切残片。四关Scene保存重开，语义保护核对仅允许死亡区几何、B四对象位置、D贴纸位置和新增D死亡对象；其他原组件和Tilemap占用/资源/矩阵/颜色保持。Room仅门方向/截图、Graph仅边方向变化，GUID/检查点/真实能力不改。备份.utmp/prologue-feedback-20261103/before。

## 网页和本地JSON

原8794服务继续使用，rooms.json冻结，不运行旧导出器。加入死亡区域开关、危险页底部整数行高度编辑/应用及撤销；导出patch.fallDeath和resolvedFallDeath，保留原生来源绑定，不把死亡区当实体地形。

本机dist/local-progress/prologue-current.json为四关当前进度，另有PrologueA/B/C/D.json。可直接导入，或刷新原Chrome网页后点击“读取 Unity 当前进度”，勾选房间，再“备份现有草稿并加载所选房间”。来源仍是冻结指纹，额外记录unitySceneSha256Current；patch.worldFrame记录实际放置，白框false，独立残片已删除，原生平台binding带surfaceOffsetY=0/colliderThickness=.3。后续写回必须按cell/sourceName解析新增项的平台原对象，按可见木板顶对齐，不重放旧半格偏移，不以新增item id查旧source id。

自动网格校准项可回退显示当前Unity进度；有用户改动的缓存优先，禁止自动覆盖。显式加载前另存完整旧store到原键派生的独立备份键；容量不足则不提交替换。主缓存键/校准备份/原Chrome草稿不清理。本地JSON由.gitignore排除，当前没有同步或发布到公开网站，原线上第15版保持；本轮仅本机网页更新。

从保存进度materialize再对比Unity实际绘制：A370/B759/C267/D705个非拾取可见矩形全部位置及Sprite匹配；D另含唯一贴纸。仍以用户明确交付的单房JSON作为下一次采用授权，不因为文件带四关就全部重写。

## 验证与限制

本轮主动MCP compile=request完成，域重载后反射确认新增_backgroundScale已加载，Runtime MVID 8e02319f-20a3-4c7a-a061-bc5512d04cf2，非编译/更新且无编译失败，随后Console error0。

短Play仅验证背景覆盖与原生平台接触，不重跑路线：实际背景42×23.625 cover=true；在独立Physics2D场景复制四个原生Box/Effector，8项“从上方落地/从下方穿过”均通过，没有移动实际玩家或授予能力。C上轮失败位置(80.485,-9.240631)以玩家真实形状复核已不再碰死亡区，底行仍可触发。保存重开四关默认出生Safe。8项新Node用例及35项直接相关既有Node用例通过；独立IAB确认加载四关、死亡区高度应用/撤销、无browser error，原Chrome未操作。Play已正式Stop，FrameworkScene clean，trial/cleaning=false，隔离库保留。未进行完整反向通行、全量或长测试，不将短接触验证冒称完整主路验收。

证据：applied.json、reopened.json、scope.json、runtime-smoke.json、c-death-regression.json、web-unity-layout-match.json、cleanup.json与截图均在evidence/prologue-feedback-20261103。新JSON在同目录unity-current-four-rooms.json也有回执副本。

## 明确后置：复刻原项目后处理

等所有关卡规范完成，并由用户与我们完成验证后，单独开展旧项目后处理复刻。先找回原项目的Volume/Profile、Bloom/颜色/曝光等真实参数、URP管线与相机后处理开关及灯光关系，再比较新项目并按原效果实现。不得仅凭截图猜参数，也不提前升级框架或修改GlobalLight/Renderer/Volume。本条列为必须接续的后期任务；本轮未实施后处理。
