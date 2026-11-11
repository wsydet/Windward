# 第二关 PrologueB 网页定稿写回（2026-11-02）

仅采用用户明确交付的(4).json中的PrologueB，导出时间2026-11-02T08:28:10.321Z。来源指纹匹配，第一关已采用指纹匹配且本轮不变；其他31个内容Scene亦不变。用户其余房间patch未采用，网页rooms.json不重导出，Chrome缓存/备份未触碰。

第二关保持roomId wwr-prologue-80db955d83d136f9及Scene GUID，65个原对象身份保留。按roomShape改1×1，外框42×24。用户草稿世界框[20,-6,42,24]，为配第一关仅对第二关作世界放置(0,-14)，最终[20,-20,42,24]；关内相对地形/平台布局不变。759个可见矩形保存重开逐一匹配。328主体、84前景、10细节、333装饰、4原生平台；328实体碰撞按主体归属核对（旧285主体对282碰撞，旧3格缺口保留证据；新稿22缺口/8多余项已修），不将背景/前景/平台烘焙为实墙。

4块原生oneWay Tilemap保留原tile/cell，使用每格矩阵对齐用户图形，无ClearAllTiles重建平台；原spawn身份及BoxCollider/Effector参数逐一重开比对一致，随图形同步到新位置，保留单向行为和所有引用。旧生成白墙及2块过期OriginalWalkingHeight工具踏板停用，原生平台不受影响。

默认出生及原检查点恢复位置(22.5,-10.09)，检查点身份/触发参数保留并同步位置；坠落危险区按主要布局变换(-.5,-8.625)平移，参数不变。镜头复用原Camera及正式Policy，1×1固定42×23.625，中心(41,-7.8125)，触发范围随房框同步，未修改真实能力装配或正式存档/路线。

第一关Right宽口web-prologue-a-right-0-2保持不变，第二关Left宽口唯一身份web-prologue-b-left-0-2；两者世界x=20、Y[-11,3]、两槽14格、相对边一致，单向A→B。graph.Validate通过。第二关Right/0仅出口Y[-4,3]；第三关仍旧口，原B→C边从候选图移出并完整保存在applied.json pendingConnections，待第三关用户定稿再配，不强接/不改第三关。

证据：[写入回执](evidence/prologue-b-web-writeback-20261102/applied.json)、[保存重开](evidence/prologue-b-web-writeback-20261102/reopened.json)、[采用指纹](evidence/prologue-b-web-writeback-20261102/accepted-draft-state.json)、[Scene保护](evidence/prologue-b-web-writeback-20261102/scene-scope-audit.json)。备份与实际执行脚本：.utmp/prologue-b-draft-20261102/before及同级。source SHA及已采用回执防重放；不要重复运行apply。

Unity MCP项目/实例正确、官方guard=null；保存重开759矩形及65身份、4原平台参数、镜头Policy、portal和图构造检查通过。MCP资源刷新完成，Console error/warning=0，原B02Candidate dirty=false，无Play。本批未修改Unity C#/asmdef，无编译改动；工具内存C#查询的中途序列化/变量作用域失败已修正后完成检查，不冒充Unity编译证据。当前未运行角色通行、死亡恢复、动态机关或统一验收，不增加人工验收计数。

网页本机8794右侧只绘制房框网格及一套草稿相机视野，去除蓝色原版框、旧粉框、金色核心框、机关参考框及重叠标签。单屏相机与42×24框左右顶对齐，底部0.375是既定视界差。左侧仍显示原版镜头。长房保持完整编辑范围，单个初始相机视界按房形居中/单屏顶对齐。绘制与框选从草稿房框内开始，未迁移任何用户草稿。独立IAB可见核对通过、error日志为空；原Chrome未操作。未上线部署，仍使用原8794。
