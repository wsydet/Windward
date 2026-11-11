# PrologueA→B→C 定向实际试玩（2026-11-02）

用户明确授权约5–10分钟定向Play，范围仅前三关，不恢复F02、不做全量测试/正式路线采用。实际包含输入适配排查的两次隔离会话，合计约13分钟，已停止，未向后续关扩展。

结论：A、B主路和A→B→C两个连接已通过真实键盘输入；B两组原生单向平台均下降落脚成功，蹬墙跳跃保持。C第一段长断崖两次尝试均未通过，停在中央落脚台左侧x80.485，随后实际接触危险死亡，不能宣称前三关完整通过，也不能仅据两个自动输入时序判定C绝对不可通。C后半路线、第三关出口、单向平台从下方穿越和镜头全范围均未覆盖。

首次正式Start预检拒绝A/B连续宽口：5个旧工具碰撞仍启用。已备份当前已采用资产，停用A RetainedPhysics_2/3、OriginalWalkingHeight_Right_0及B RetainedPhysics_0/1，保留对象身份；再次正式Start预检通过。没有重放旧JSON或重铺用户地形。保存Scene触发Unity的Tilemap派生Sprite缓存重排，语义比较确认全部原格位/Tile资产/矩阵/颜色、原对象ID及其余组件字段保持，业务差异仅这5对象Active由1改0。A/B adopted-current SHA已更新，原历史SHA和失败记录保留。

原输入工具Queue单次事件未稳定维持长按，第一次会话用于排查，未作为产品失败；第二会话改为UniTask逐帧QueueStateEvent，走原InputSystem和实际运动/物理，不写角色姿态、速度、血量或授予能力。沿用原LegacyDiagnostic装配，实际具备本关现有跳跃/蹬墙/挥旗，不能当作正式解锁进度验收。runtime脚本均MCP内存编译，不修改项目C#/asmdef。

A默认出生(-18.5,-13.11)落地，连续台阶及两段断崖完成；A→B自然进入后跨房计数1；B两组木平台落地中心Y=-10.61，越过右高墙后进入C，跨房计数2，全程记录玩家数量1。C两次实际危险死亡后均恢复到(64.5,-4.11)，原检查点prologue/1194812985/6271823670815076622/checkpoint-9025530827235013759，当前房间仍C、血100、落地、完成恢复2。

原B02Candidate已由正式Stop恢复，dirty=false；trial/ready/cleaning/play=false，输入设备0、输入焦点设置恢复PointersAndKeyboardsRespectGameViewFocus，runInBackground=false，LastError=null。资源经MCP强制刷新完成，Console error=0。无新Unity代码改动，无新增编译要求。原Chrome、本机8794、缓存与草稿及冻结rooms.json均未操作。A/B以外的已采用C/D/FirstStep Scene SHA不变。所有隔离库原处保留。

后续优先在C首段长断崖复核起跳高度、挥旗时机、向中央台的回贴与蹬墙窗口，再判断是否需要调整落脚面；不擅自缩短用户间距、增加能力或移动机关掩盖问题。尚未统一验收。

证据：[汇总](evidence/prologue-abc-play-20261102/summary.json)、[初次启动阻挡](evidence/prologue-abc-play-20261102/start-blockers.json)、[修复](evidence/prologue-abc-play-20261102/stale-helper-fix.json)、[语义保护](evidence/prologue-abc-play-20261102/semantic-protection.json)、[停止前恢复状态](evidence/prologue-abc-play-20261102/runtime-last-state.json)。详细逐帧输入与截图同目录，第一次输入工具排查原迹在.utmp/prologue-abc-play-20261102。备份在其before子目录。
