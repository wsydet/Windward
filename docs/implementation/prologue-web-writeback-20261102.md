# 第一关网页定稿写回与平台／分层编辑

用户以 `Windward-地形草稿-2026-11-02 (3).json` 明确授权第一关写回 Unity，继续自行调整第二关。文件中32房多数为上一轮自动坐标校准，本次仅写回 PrologueA，不批量采用其他房间。

## Unity 已保存内容

- 原 roomId `wwr-prologue-e918f1e550fd598f`、Scene GUID、47个原 GameObject 身份保留。主场景与源对象不重建；通过原生 Tilemap 重铺当前用户格位并设置每格变换矩阵，对齐资源原 Pivot，未拉伸地块。
- 248格实体主体、74格前景、9格细节和39格装饰按草稿保存。隐藏碰撞原稿有20格缺口与2格多余项，按原版主体层／碰撞层217格一一对应的归属关系同步为248格实体；不改变用户可见布局。
- 旧生成白墙与8个已删裁切碎片仅停用，保留原对象身份。原生机关不改参数；坠落危险区按用户主体位移(-1.5,-7.625)平移。原出生点从(-17,-5.9650207)衔接至新落脚面中心(-18.5,-13.09)，原检查点身份保留并同步触发和恢复字段；第一关隔离效果Config同步新出生。
- 右侧第0～1槽合并为唯一Opening `web-prologue-a-right-0-2`：slotCount=2，世界可通行纵向范围[-11,3]，仅出口。不能用两个单口／重复触发器代替。
- 第二关当前仍为旧窄入口且范围未对齐，原A→B边保存在回执pendingConnections中，从候选Prologue_Graph暂移出以保持图可验证；不强接窄口，不改第二关。第二关定稿后按同宽槽组与实际范围再配对。

本批保存回执：[applied.json](evidence/prologue-web-writeback-20261102/applied.json)。原Scene／Room／Graph／第一关ReviewTrials备份位于`.utmp/prologue-draft-20261102/before`，上传原稿和确定性写入计划、MCP执行正文位于同级。

## 已完成验证

MCP官方guard返回null、项目路径与实例正确、空闲非Play。248个实体格中心检查通过；保存重开后370个可见矩形与网页定稿坐标逐一核对，误差小于0.001，见[reopened.json](evidence/prologue-web-writeback-20261102/reopened.json)。经MCP强制资源刷新完成，Console error/warning为0；本轮没有修改Unity C#源码，不以JS检查冒充Unity编译。原B02Candidate现场保留，未Play／F02。用户网页定稿不等于完整玩法验收。

正式制作回执已写入`docs/implementation/room-production/wwr-prologue-e918f1e550fd598f/20261102T0651453316924Z-whitebox.json`。实际Unity静态预览见下图；宿主共享背景沿用正式配置。

![Unity第一关保存后预览](evidence/prologue-web-writeback-20261102/Unity-PrologueA.png)

## 网页反馈修复

第二关木平台的oneWay Tilemap此前作为reference锁定；现在为platform编辑角色，记录tilemap/cell、原生spawn绑定和单向意图。拖动后物理参考框同步；复制／导出保留绑定信息。后续写回第二关必须保留原Effector及关联机关对象，不能直接套用第一关仅普通地块的写法。

图层面板新增编辑分组（地形／背景装饰／平台／实体碰撞），每层显示/隐藏、参与编辑、单独编辑可独立控制。背景单独编辑时可穿过前景命中，隐藏层不参与命中；地形可勾选关联碰撞。分层和可见状态不改用户草稿几何。

出入口面板新增连续长度，设2后点击起始槽，会保留单组count=2；接口列表显示2槽，关闭×关闭整个组。第一关已按用户两个相邻出口的意图在Unity中合为宽口。原浏览器刷新即可使用，保留当前缓存和自动备份。

19项Node检查通过，末轮针对平台、分层、连续宽口3项复核通过。浏览器独立8795地址实测木平台两块框选拖动、背景16项独立选择和微移、两槽出口单组创建／显示／撤销。新增资源版本标记防止浏览器混用旧ES模块。未触碰原Chrome当前编辑内容。

网页源rooms.json/Scene指纹基线保持冻结，避免重导出覆盖用户第二关等草稿。回读已写回第一关须支持原生每格矩阵，旧export_rooms.py不能直接忽略矩阵再次提取。下一步为用户继续逐房布局、逐份回写，最后统一验收。
