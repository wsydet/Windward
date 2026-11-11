# 小关编排节点界面（2026-10-28）

> **森林长段实际候选（2026-10-29）**：ForestBranch20261029中的Mushroom Forest已使用1×2制作版型，不再仅有内存尺寸示例。它仍对应同一有效跟随镜头身份，原34单位高限位形状保持。新增教学段720×396与跟随段720×612预览，均含正式宿主森林背景，NPOT None；长段取景的背景预览副本按统一比例覆盖取景，不分别拉伸XY，也不修改运行背景。画布继续固定100%、仅平移。实际通行/跟随验收及未覆盖范围见[本轮记录](stage2-forest-branch-20261029.md)，下文保留原界面轮时点。

> **森林接续与100%平移修正（2026-10-29）**：修复未解析style.scale导致的平移回弹；平移请求(123,90)保留为设备像素取整后的(122.666664,90)，非均匀缩放(2,.5,1)仍恢复(1,1,1)。无选中且两节点本可完整放入视口时只平移居中，放不下仍定位单关，不缩小图。节点摘要固定3条单行/省略/tooltip，避免长状态压按钮；程序换图时选择器同步。森林两节点已含共享背景预览，其限定运行和Windows结果见[双节点验收](stage2-forest-entrance-20261028.md)，不扩大为其余森林/山顶或评级通过。编译中出现的过时API警告及translate类型错误已修正，最后新程序集cf60c82e-d445-4282-993a-9c48e4396a9b、无编译失败，Console新读0后再Play/构建。

> **最新背景合成增量（2026-10-28）**：预览现已解析当前编排的唯一正式宿主，合成共享背景与独立小关内容；序章四张截图已更新并查看，旧无背景图保留。没有正式宿主/存在歧义或源场景未保存时明确报错。固定100%与NPOT None保持。详见[共享背景预览](stage2-room-preview-background-20261028.md)；下方“只渲染独立内容”等描述保留旧时点。

> **最新修正：固定100%与截图比例（2026-10-28用户反馈）**：取消整图自动缩放和滚轮缩放，移除缩略导航；“适应全部”改为“定位小关”，只按固定1:1平移。1×1节点在局部与显示空间均为270×270，2×1/1×2尺寸规则保持。实际发现四份720×396的PNG被TextureImporter默认ToNearest重采样成512×512，造成横向挤压；已逐份改为NPOT None重新导入，实际Texture均恢复720×396，生成器也采用None并按源尺寸设置上限。PNG原字节、截图GUID及小关引用保持。截图在节点内仍等比适配，不做横纵独立拉伸。下文缩放/全图适应描述保留上一版时点，以本段为准。

> 已主动编译并加载Editor MVID fdb9892a-1d4d-4014-b913-196ff41ef2c2，最新Console0错误/警告。滚轮、旧FrameAll、主动设置不等比例缩放后均回到(1,1,1)，图数据未变；见[检查](evidence/room-graph-nozoom-20261028/checks-final.json)、[导入修正](evidence/room-graph-nozoom-20261028/texture-import-fix.json)、[最新窗口](evidence/room-graph-nozoom-20261028/final-window.png)。仅短Edit验证，无新Play/构建。新的保护基线在`.utmp/room-graph-nozoom-20261028/`，本次未修改关卡内容或路线。

接续[序章四节点](stage2-room-coverage-20261028.md)。本轮响应用户的节点拼装界面要求，替换原固定滚动画布；范围是Windward编辑器界面与Editor制作信息，不扩展运行关卡、能力或正式路线。

## 已实现

- Unity GraphView / UI Toolkit节点画布：滚轮缩放、中键平移、标题拖动、框选、全图适应、缩略导航及四边针脚。没有安装新包或引入新依赖。
- 一个小关一个方块；名称可在方块内填写，显示截图、占屏尺寸、所需能力、未评级标识和实际验收记录。侧栏维护详细挑战依据、截图及到达预设，保留正式单关入口与停止恢复。
- 端口按小关连接边界归一化到对应上/下/左/右位置，沿用各边三槽；仅启用的接口可连，灰点表示未启用槽。双向槽有蓝色入口和绿色出口两枚针脚。针脚内收12px以命中节点，沿边比例与实际锚点不变。
- 从出口拖到兼容入口建立单向/双向连接；删除线、移动节点及对接排版支持Undo/Redo。占用端口不会被新连线静默替换；边、方向及真实锚点均校验，不齐时报告实际距离，不移动运行内容。
- “对接排版”按图块尺寸与所连边位排版，线条保留阅读间距，回环保留曲线。图位置与authoredWorldOrigin分离，不修改地图、Grid/Anchor、碰撞、实际出生点或出口触发区。
- 占屏使用“宽×高”：1×1方块270×270，2×1横长540×270，1×2竖长270×540。此项目前只描述制作版型，不推导世界单元数，不缩放内容/连接边界，不宣称已经制作长小关。
- 截图可拖入Texture2D，或从独立内容场景捕获。在隔离PreviewScene中使用URP单相机请求和中性预览照明，不启动Gameplay、不切换或保存当前场景；捕获后释放预览Scene、Camera、Light及RenderTexture。每次使用新路径，截图位于内容旁的Editor/RoomPreviews，引用与占屏信息均仅在Editor编译字段中保留，不将截图带入Player。

序章四小关均保持真实1×1，仅为它们补充静态截图及新的图排版。**截图是制作预览，不替代真实运行证据。** 2×1、1×2使用内存副本做界面验证，结束后已释放，没有制作或采用假长关。

## 验证

本轮只执行与界面直接有关的短Edit模式检查，无新Play、长路线回归或Windows构建。此前C连续路线未通过的结论保持。

- 主动经MCP请求编译，最新Editor MVID dffab7f2-26db-4cf1-b604-c2cb667f52db、游戏Editor程序集MVID bd60c0a5-009d-4244-955a-41b206b0de98 已加载，scriptCompilationFailed=false，非编译/非导入后读取Console。[编译](evidence/room-graph-ui-20261028/compiled-final.json)。
- 首版边宽在边加入面板前设置导致NullReferenceException，已修复并重新编译。初始同时出现的6条包内空Editor asmdef诊断沿用历史记录，未修改PackageCache。[首轮Console](evidence/room-graph-ui-20261028/console-initial.json)。最新读取Console为0条。
- 通过EditorWindow.SendEvent投递MouseDown/MouseDrag/MouseUp，实际经过GraphView端口交互链将B→C连接数从2恢复3；不宣称人工鼠标签收。端口外置命中问题在此检查中发现并修正。
- 删除后连接数2，Undo回3，Redo回2，再Undo回3；已占用槽拒绝，实际未对齐锚点拒绝并报告40.667距离；平移/缩放未改变图数据或世界原点。[交互](evidence/room-graph-ui-20261028/interaction-final.json)、[占用校验及版型](evidence/room-graph-ui-20261028/connection-checks.json)。
- 标题拖动实际改变图位置，Undo恢复，authoredWorldOrigin保持(0,0)。[节点拖动](evidence/room-graph-ui-20261028/node-drag.json)。
- 四份静态内容截图成功生成；预览场景完整释放，原B02Candidate保持干净。最终仍有SceneView自带灯光预览场景，自建截图对象已释放；详见[预览归属](evidence/room-graph-ui-20261028/preview-and-authoring-state.json)。占屏尺寸持久化字段默认1×1，临时副本2×1/1×2的节点几何符合预期。
- 桌面工具只返回了其他Unity项目，未对它们操作。窗口图通过锁定Windward实例的CaptureEditorWindow获取；高DPI离屏捕获时临时补偿根元素的缩放/偏移，捕获后恢复，不写入UI资源或用户系统设置。[尺寸示例](evidence/room-graph-ui-20261028/size-example-final.png)中的长方块仅为内存界面样例。

## 入口和边界

菜单：`Windward > Level Authoring > 二维小关编排`。选择`RoomCoverage20261028/Prologue_Graph.asset`，点选节点维护信息；拖绿色出口到亮起的蓝色入口连线。侧栏/方块“单关试玩”进入到达状态选择，再走正式试玩；默认不自动授予所需能力。

E05-R1/R4、W20的编排制作体验增量已实施；评级刻度、逐关评级、X和A→X→B未完成。R3森林/山顶覆盖与C完整内部路线仍待后续，W19—W21及第二阶段整体不签收，不启动阶段3。

本轮新增13290文件起始SHA基线和必要源副本，路径`.utmp/room-graph-ui-20261028/`。只改现有窗口、描述的Editor字段、四份序章候选描述和图布局，加新编辑器文件、预览图及记录；原A/B样板、内容场景、正式三关、Scheme、包/模板与真实存储需按最终保护回执保持。未提交/推送/发布。


最终保护：13290个起始文件中13280个保持，10个预期变更（2份原代码、4份候选描述、1份图布局、3份文档），无非预期差异。原内容场景、既有A/B样板、34份包字体源与真实存储基线保持；新脚本/样式/截图及其meta为本轮新增。[保护回执](evidence/room-graph-ui-20261028/protection-final.json)。

最终仅保留一个编排窗口，已指向序章正式候选图并选择C，侧栏可选6份到达/范围预设。B02Candidate单场景干净、非Play/Trial/清理，自建截图预览对象为0；Unity另有一个SceneView自带CustomLightsScene，仅含3个SceneLight，未擅自关闭。四份描述和图已显式保存且不脏。[最终编辑器](evidence/room-graph-ui-20261028/final-editor.json)、[最终Console](evidence/room-graph-ui-20261028/console-final.json)。四小关真实版型均为1×1；[实际编排窗口图](evidence/room-graph-ui-20261028/final-window.png)与[临时长版型示例](evidence/room-graph-ui-20261028/size-example-final.png)分别保留。

四份小关描述剔除新增Editor名称/尺寸/截图字段后，与起始文本完全相同；章节图剔除graphPosition后与起始相同，运行身份、连接、原点等保持。[语义保护](evidence/room-graph-ui-20261028/semantic-protection.json)。

首次直接屏幕像素读取未命中目标窗口，未保留该无效图，也不作为证据；后续改用锁定目标的CaptureEditorWindow。完整窗口图与尺寸示例均为实际UI渲染，没有另绘界面原型代替。


固定比例修正最终保护：13327个起始文件中13317个保持，仅3份Editor代码、4份预览PNG的meta和3份文档为预期差异；四张meta仅将nPOTScale从1改0。原PNG字节、小关描述/编排数据、所有内容场景、34包字体源和真实存储基线保持。[保护回执](evidence/room-graph-nozoom-20261028/protection.json)。最终非Play/Trial、B02Candidate干净，画布(1,1,1)，截图导出时临时DPI根变换已恢复。[最终现场](evidence/room-graph-nozoom-20261028/final-editor.json)。
