# 小关尺寸与外围接口修订 · 2026-10-30

用户纠正“所有版型固定十二槽”：1×1为12，1×2／2×1为18，1×3为24。矩形宽w×高h时，上/下各3w，左/右各3h，总数6(w+h)；内部拼接边不设口。槽位只登记实际需要的入口/出口，不要求开齐。仍按同一镜头段、稳定roomId和独立内容组织，不因占屏尺寸拆关。评级、第三阶段能力和历史原生退出异常不扩展。

## 保护与实施

修订前对现有`ForestWest20261030`及其证据共1545文件记录SHA256，三份待改C#原字节备份在`.utmp/stage2-room-sized-ports-20261030`。这不是全部工作区的完整字节备份；此前19703文件保护基线继续保留。原十四候选、十六节点West内容、原三关和所有旧证据不原地迁移。

运行数据新增显式版型及运行时宽高，旧未登记资产继续按旧十二槽读取，不自动保存/迁移。尺寸版型每个外围屏幕单元有三个槽；横边从左到右、竖边从上到下编号，每个单元内仍取区段1/6、1/2、5/6。固定区段限定在对应外围单元边内；未登记区段的单元使用对应边界段。不是此前尚未批准的逐槽任意锚点例外。

图仍固定100%、按占屏宽高显示节点、截图等比；增加实际外围槽数量。尺寸版型的宽高与正式端口结构绑定，侧栏不允许只改显示尺寸而留下失配端口。旧版型明确提示兼容十二槽；不把显示版型修改当作接口迁移完成。用户进一步确认四边均可对接、入口和出口可以同边；新界面将未启用槽从边框中心6px实点改为内收20px、14px的可选灰圈，点击定位接口；蓝入口/绿出口仍独立。发现GraphView选中边框自带内部padding后进一步内收，并给标题、操作按钮留出端口边缘空间。不限制一关必须对边穿越，也不自动启用全部槽或制造通道。试玩列表显示实际入口键、单关/相邻组合及挥旗状态，不把历史预设文件名中的旧槽号继续显示为当前接口。

独立修订目录`Assets/Game/Development/Windward/LevelAuthoring/ForestWestPorts20261030`。迁移先对源资产计算全部映射，保持启用口实际锚点/出生/触发尺寸，再复制内容/描述/图/预设，并同步实际内容Portal键、图连线、Trial入口。未知/不适配几何明确失败，不移动地形、修改手感或删除校验。roomId和检查点/拾取ID保持；复制产生新资产GUID，引用必须指向新候选。

## 当前实际结果

- C#已通过MCP主动请求导入/编译，加载新运行程序集MVID `8737e20c-45dd-40e1-8eda-3080b597e8fc`；新端口API与迁移类型已加载，isCompiling=false、isUpdating=false、scriptCompilationFailed=false，随后Console错误/警告0。
- 候选已完成16节点、15连接、180份冻结预设，见[独立核验回执](evidence/stage2-room-sized-ports-20261030/migration-verified.json)。Mushroom Forest为1×2／18槽，Crossroad为1×3／24槽，其余1×1／12槽。所有既有启用口的锚点、出生、触发尺寸及方向保持；旧槽→新槽逐口落盘，例如Crossroad Left/2→Left/6、Right/0→Right/3、Right/2→Right/6，Mushroom Forest Left/1→Left/3。
- [16份完整内容文本对照](evidence/stage2-room-sized-ports-20261030/content-copy-proof.json)在仅还原新资产GUID及明确的Portal键映射后全部一致；未重铺地图、改变内部机关或危险区。[24入口与2检查点预检](evidence/stage2-room-sized-ports-20261030/preflight-complete.json)错误0。
- 首次复制在“图仍引用源房间”断言处被拦，原始[failure.json](evidence/stage2-room-sized-ports-20261030/failure.json)保留；Unity目录复制不自动重映射该批资产引用。已显式重映射新目录内对象引用，并从保留副本接续，未重复复制；修订后主动MCP编译、运行MVID保持8737e20c，Editor MVID为bedcb221-126a-4e93-a4c7-86786990e516，非编译/更新、编译未失败且Console错误/警告0，见[编译回执](evidence/stage2-room-sized-ports-20261030/compiled-r2.json)。后续查询空结果，用户两次确认仍在编译/导入，保留原修正请求等待，不重复触发。磁盘已见16描述和180预设图引用改入新目录，仍需最终回执和验证。
- 迁移执行完毕时，首份总结因直接JSON序列化Unity Vector2的normalized循环引用而未写出，[原失败](evidence/stage2-room-sized-ports-20261030/resume-failure.json)保留。改成显式数值数组后只核验已完成副本并补新回执，没有重跑复制或迁移。上述初期“等待编译/导入”是用户现场反馈，不据此宣称MCP已验证编译完成。
- [五种尺寸模型检查](evidence/stage2-room-sized-ports-20261030/model-check.json)：1×1=12、1×2=18、2×1=18、1×3=24、3×2=30，默认外围锚点、重复槽拒绝及旧版读取通过。[同边独立入口/出口](evidence/stage2-room-sized-ports-20261030/same-side-directions.json)仅是内存图校验通过，不计物理通行。[实际界面事件](evidence/stage2-room-sized-ports-20261030/four-sides-interaction.json)确认Travel四边槽均显示、灰圈全部在节点内、Top/0经MouseDown/MouseUp实际选中、比例1；Right侧为2灰圈+1已启用槽，其余各3灰圈。
- 尺寸版限定Editor复验[9/9通过](evidence/stage2-room-sized-ports-20261030/runtime-selected-r1.json)：两Crossroad入口Ready、C↔T/C↔F、Save/Death T/F和Cancel；严格往返保留原玩家/会话/镜头及完整邻居增卸载断言。每项停止后Play/Trial/Cleaning=false、LastError=null、原B02未脏。后台启动阶段沿用观察器临时后台运行/FPS设置并提前记录原值，startup-pacing回执保留；结束背景设置false且临时键盘0，不修改正式初始化或游戏输入。
- 最后界面标签修订主动MCP编译并加载Editor MVID `4f5183c2-8156-4f60-a4f5-c8b5859ad5b2`，运行MVID仍8737e20c；非编译/更新、编译未失败、Console错误/警告0，随后才构建。实际标签为`Left/6 · 相邻组合 · 挥旗可用`，见[构建目标/程序集](evidence/stage2-room-sized-ports-20261030/build-plan.json)。
- [Windows Development R1](evidence/stage2-room-sized-ports-20261030/build-r1-result.json)成功，63.43s、219.12MB、0错误/警告，新路径`Builds/Windows64/Stage2-RoomSizedPorts-R1-20261030/Windward.exe`。限定[Player回执](evidence/stage2-room-sized-ports-20261030/player-31f2aec88ac44c0e83f278d7a49ae72f/summary.json)：READY，C→T原检查点保存继续、同run、maxPlayers=1、maxDeaths=0、roomErrors=[]、邻居6→2、菜单清理0玩家，scenarioPassed/ passed=true，exitCode=0。不外推Player危险区、机关、全路线或历史原生AV结论。
- 构建前已捕获两份TMP字体生成内容写回；构建流程后两文件已回到原始哈希，因此本地还原脚本无需再次覆写字体，仅按起始脏字节还原ProjectSettings已知预加载项。[还原记录](evidence/stage2-room-sized-ports-20261030/build-side-effects-restored.json)、[最终Editor](evidence/stage2-room-sized-ports-20261030/final-editor.json)记录5份字体及source/material/atlas dirty全false；20项目字体文件最终无差异。构建前生成字节、旧基线与还原回执分别保留。
- Crossroad↔Travel上口尚未新增，不把当前下口通过当上口通过。需先按新尺寸布局核对原通道、合法出生和接线，再按本轮明确范围运行。Travel两条完整路线仍待完成；没有因尺寸版9项通过而将旧31/33改成33/33。

## E/W范围

E05-R1仍为原三主题部分覆盖；E05-R2保留原样板/已通过候选，新增尺寸结构已编译、16内容接线/24入口2检查点预检/9项限定运行及新构建/限定Player通过；E05-R3/W19保持十六节点候选、全三主题未完成；E05-R4/W20尺寸接口和四边显示增量通过，逐关评级及X未做；W21不签收。West旧范围核对31/33通过，Travel两条完整路线仍失败/未完成，详见[West记录](stage2-forest-west-20261030.md)。旧West R1/R2与本次独立尺寸R1构建分别保留，不相互冒充覆盖。

[最终保护](evidence/stage2-room-sized-ports-20261030/protection-final.json)：19703个原有文件仅9个范围内变更，无非预期变化；旧West候选/证据1545文件、此前候选/证据无差异，20项目字体/34包字体无差异，真实存储保持，ProjectSettings还原到起始脏字节。最终非Play/非试玩/非清理、B02单场景未脏，设备只有Keyboard/Mouse/Touchscreen，没有本轮临时键盘。编排窗口已指向尺寸修订图，固定100%。局部图捕获仅作界面证据，不代替上述运行/构建回执。
