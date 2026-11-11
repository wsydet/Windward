# 森林四节点内部路线与原机关补齐（2026-10-29）

接续[四节点限定验收](stage2-forest-branch-20261029.md)。本轮先在同一已授权四节点范围补齐其余3原蘑菇和两条尚未明确逐条触发的危险区；不扩其他森林/山顶，不重跑上一轮33项。两新段的完整入口路线仍不预先记通过。

> 最终结果：6项局部原机关/准确危险区身份补齐，以及另行明确授权的3条从入口完整主路线，9项选定Editor回执均通过，1388采样/镜头归属偏差0/最多1玩家。MF主线实际串起4原蘑菇、4次既有挥旗和1次已有墙跳，抵达原右检查点，同一player/run/BGM一次、无死亡/复生。两份小关描述的挑战依据和验收记录已更新；其他字段、原内容/接口/运行代码不变。早期失败和已否定假设保留，下面“正在运行/尚待”只表示发生时点。其余森林/山顶、可选分支、后续出口、评级/X及W19—W21整体未覆盖；本轮无新构建/Player主路线验收。

## 起始与边界

MCP固定Windward@14c64878d656e2e5，实际根C:/Users/wuyu/My/Windward，Unity6000.5.4f1；B02Candidate干净、非Play/Trial，起始Editor MVIDf7d1d37d-96e4-440b-92a6-963164f70e52保持。新基线`.utmp/stage2-forest-routes-20261029/before.json`保护13961份已有文件，Git3037条已有脏状态另存；不是把这些改动视为本轮新改动。

原三关、上一轮四节点场景/图/身份、Scheme、所有包/模板、既有存储和旧回执保护。本轮先只新增Editor观察器；不写运行位置/速度/能力/机关/相机，不调用TryEnter制造接触，走正式试玩和虚拟键盘。

## 已准备的用例

- M-UpperChain：从原315962002检查点起步，沿原地面跳到334431509蘑菇，再连续到56593674蘑菇；以原Launched事件和后续真实上升判定。不是从帽面内部启动。
- M-Lower86：从同一个合法检查点起步，沿原平台下落至812767135蘑菇，观察实际触发和后续上升。
- J-Hazard180：从已通过正式预检的(33.5,26.66)起跳触发原蘑菇，故意进入1803962457危险柱，记录致死时重叠的StableId并完整恢复/继续输入。
- M-Hazard526：从正式左入口起跳进入526585501原竖向危险区，同样要求准确接触身份和完整恢复；不只凭死亡位置推断。

组件源参数与碰撞范围只读核对见[mushrooms](evidence/stage2-forest-routes-20261029/mushrooms.json)、[hazards](evidence/stage2-forest-routes-20261029/hazards.json)。局部起点扫描只是准备，不替代原机关运行；无地面支撑/重叠点仍由正式校验拒绝。[起点预检](evidence/stage2-forest-routes-20261029/local-starts.json)。

## 编译与运行过程

新增文件首次只请求scripts编译未被AssetDatabase导入，已核对Imported=false后显式刷新all并请求编译；首次实际编译发现观察器字符串Key与InputSystem.Key枚举同名，14条编译错误保留在[原始Console](evidence/stage2-forest-routes-20261029/compile-initial-errors.json)。已改用明确InputKey别名，再主动MCP编译，新程序集9dfc9801-1c01-4287-bb27-4d71a9062bee已加载，非编译/更新、scriptCompilationFailed=false，新读Console0后才进入Play。[本批加载证据](evidence/stage2-forest-routes-20261029/compiled-initial.json)。此前6条已有包空Editor asmdef诊断没有通过改缓存处理。

局部补齐已完成6项有效通过回执，见[汇总](evidence/stage2-forest-routes-20261029/local-summary.json)：770采样、镜头归属偏差0、最多1玩家。原上方334431509/56593674连续触发、原下方812767135实际触发及后续上升通过；结合上一轮1951360969和教学段1215955169，当前候选五只原蘑菇均有实际触发证据。519045362、1803962457、526585501、1879551495四条危险区均有健康降零时真实重叠StableId、完整恢复和继续输入后ground=true/idle/health100的回执，同一player/run、BGM一次保持。

两次选错危险区的失败完整保留：M-Hazard526从左下起跳实际中了1879551495，改为从原右检查点经上方两蘑菇接近后才准确触发526585501；J-Hazard519从右往左迟停实际中了1803962457，后按原台阶边缘提前释放左输入再下落，准确触发519045362。只修输入，不调地形、危险区或运行状态。观察器补充terminal快照，不能再将最后一次25ms抽样等同于完成时刻。

输入修订均主动MCP编译后再读Console0；局部最终MVID0fd1103e-637a-4a5d-b10a-ef6287b0e216，运行程序集始终bd60c0a5-009d-4244-955a-41b206b0de98。每项清理恢复干净B02现场。

## 新的完整主路线授权与执行

用户明确回复“授权这组三条主路线”，[授权](evidence/stage2-forest-routes-20261029/full-main-route-authorization.json)和[已准备的三个正式入口/目标](evidence/stage2-forest-routes-20261029/full-main-route-plan.json)独立保留。范围为教学段Bottom/0→Right/2正式单关、同一路线继续按邻接进入跟随段原下检查点、跟随段Left/1→原右检查点；不扩其他森林/山顶、可选分支、评级或新能力。预计15—25分钟，输入修复耗时不确定。

新增的主路线输入计划只扩Editor观察器，没有改运行脚本、原机关/地形/资产连接。主动MCP编译，新程序集77d30cf1-f052-4dee-ab7a-5441b4b8056a已加载、hasMainPlan=true、无编译失败、Console0后开始三项；[本批加载](evidence/stage2-forest-routes-20261029/compiled-main-initial.json)。通过要求从正式入口连续输入至指定终点、无死亡/复生、同一player/run、唯一玩家和BGM一次；局部通过、中途另起点或死亡恢复都不能替代。当前实际运行中，后续只按真实回执续记。

E05-R1/R3仍部分，R2既有限定样板保持；R4未评级、未制作X，W19—W21及阶段2不整体签收，阶段3不启动。

## 主路线运行增量

教学段单关及邻接主路线已在`editor-7bf7ba8037c94733896773306ea96a5b`通过。从正式Bottom/0(25.5,23.66)起步，沿原台阶、原蘑菇及一次既有挥旗跨越危险区；单关在右端关内站稳，相邻项继续进入Mushroom Forest原下检查点，远端内容按预期卸载。两项均同一player/run、BGM一次、无死亡/复生、镜头归属偏差0，没有从中途局部点替代入口。

Mushroom Forest主路线前三次真实失败均保留：首轮底部→右下蘑菇高度不足撞原平台侧面后死亡；第二轮已触发右下蘑菇，转左上平台仍不足；第三轮延长Space保持没有解决问题。重新读WindwardFlagDefinition确认空中自动回弹由动作时间和既有轨迹决定，与JumpHeld无关；因此“按久一点能增加自动回弹高度”的输入假设被否定，不改手感补偿。后续改为靠近原蘑菇上升顶点再反向挥旗，必要时真实输入当前Scheme已有墙跳。不启用新能力，不修改运动值、地形、机关或起点。

墙接触读取初写成bool，Unity实际ContactWall为方向int，2条CS0019编译错误被主动编译检查发现、修正为!=0；没有在失败状态进入Play。修正后的新MVID803594ba-572e-4485-8dd1-55e7869664dd、无编译失败、Console0后继续限定MF一项；此前已通过的教学两项不重复运行。

## 最终主路线结果与制作信息

[本轮9项汇总](evidence/stage2-forest-routes-20261029/summary.json)逐项链接通过回执和清理结果，早期失败原文件不删、不覆盖。共1388次采样、镜头归属偏差0、最多1玩家；9项结束均回到非Play/Trial/清理、干净B02。局部6项与主路线3项范围分开统计，不能用局部起点代替主线入口。

| 主路线 | 实际输入/终点 | 回执 |
|---|---|---|
| 教学正式单关 | Bottom/0(25.5,23.66)→右端(58.8450623,22.6400146)，最终ground=true/idle；1原蘑菇、1挥旗，本次台阶样本还有1次已有墙跳 | [173采样](evidence/stage2-forest-routes-20261029/editor-7bf7ba8037c94733896773306ea96a5b/J-MainSingle.json) |
| 教学相邻主线 | 同一底口起步→原右端→MF原下检查点，最终(70.077034,14.6400118)站稳；1蘑菇/1挥旗，此次台阶输入未出现墙跳；内容从4份收敛2份，实际相邻切镜 | [208采样](evidence/stage2-forest-routes-20261029/editor-7bf7ba8037c94733896773306ea96a5b/J-MainAdjacent.json) |
| MF正式单关 | Left/1(64.5,19.66)→原315962002右检查点，最终(95.18886,33.63999)站稳；1951360969→812767135→56593674→334431509共4原蘑菇、4挥旗、1已有墙跳 | [237采样](evidence/stage2-forest-routes-20261029/editor-84145b8f39f4444c80ca219b084a9802/M-MainSingle.json) |

三项均保持同一player/run、BGM一次、health100、无死亡/复生/恢复，最终ground=true/idle；MF当前镜头身份始终同一个跟随段，Crossings0，镜头Y实际范围20.99976—32.8719025。没有把跟随移动、混合或挥旗表现拆成新小关。三条完整主线均到本轮已明确的右端/检查点，不代表所有可选分支、所有出入口或下个小关连接已经覆盖。

MF最后一轮通过的关键是等原右下蘑菇更接近上升顶点、先向左移动一段再转向出手；没有依赖无效的“持久按Space提高自动回弹”假设。76→82原平台侧面实际使用一次当前Scheme已有墙跳修正，轨迹包含真实wall-jump状态。其他三次主线失败、两次选错危险区和编译失败全部留存；不通过移玩家、改速度、关碰撞或删验证使路线通过。

`JumpMushroom.asset`与`MushroomForest.asset`只更新`_challengeEvidence`和`_validationStatus`，把实际主线和原机关/恢复证据显示在小关信息中；所需能力仍未指定、Grade仍未评级，没有按本次样本反推最低能力要求。[制作描述语义证明](evidence/stage2-forest-routes-20261029/description-semantic-proof.json)两个otherFieldsUnchanged均true：排除这两个说明字段后，身份、场景/GUID、接口、出生、原点、依赖、检查点、截图、版型和评级等字段完全相同。修改前的源字节副本另存`.utmp/stage2-forest-routes-20261029/descriptions-before/`，不覆盖旧未提交修改。

本轮只新增Editor观察器和输入计划、维护制作说明与证据，运行程序集仍bd60c0a5-009d-4244-955a-41b206b0de98；内容场景、接口、正式配置/Scheme和运行代码未改。因此没有重复Windows构建，也没有执行Player完整主路线。上一轮[四节点Windows/Player限定证据](stage2-forest-branch-20261029.md#新windows构建和player)继续保持其原范围，不能描述为本轮三条主线也已在Player通过。旧Graphics Ring Buffer警告、历史原生AV独立保留，不扩引擎调查。

## 最终现场、保护与E/W边界

[实际编排窗口](evidence/stage2-forest-routes-20261029/graph-final.png)保持100%、仅平移，MF仍为1×2且含背景等比预览，已查看；CaptureEditorWindow只针对本项目窗口，临时高DPI根变换捕获后已恢复Null，不改UI样式或系统设置。

[最终Editor](evidence/stage2-forest-routes-20261029/final-editor.json)：B02Candidate单场景干净，图和4描述均不脏，非Play/Trial/清理/编译/更新，观察器游标空、测试键盘剩余0。最新Editor程序集803594ba-572e-4485-8dd1-55e7869664dd已加载、scriptCompilationFailed=false，后续只有说明资产保存/定向刷新，没有再改C#。[最终Console](evidence/stage2-forest-routes-20261029/console-handoff.json)新读0条错误/警告。

[本轮保护](evidence/stage2-forest-routes-20261029/protection-final.json)：13961份起始已有文件中13956份保持，只有两份制作描述的两个说明字段、三份既有文档为预期变化，非预期0。所有正式三关和旧/当前内容场景、认可Scheme、图/接口、旧A/B及森林入口候选、项目字体、34包字体源、真实存储和包/模板保持。本轮新增脚本、工具与证据单列，不提交、推送或发布。

| 项目 | 本轮增量 | 当前未覆盖 |
|---|---|---|
| E05-R1 | 已有稳定镜头小关/真实接口沿用，无新身份或重铺 | 最终小关总数未定，另64条危险区归属仍待审查 |
| E05-R2 | A/B及四节点既有限定样板通过保持 | 不等于原三关组合覆盖 |
| E05-R3 / W19 | 当前教学/跟随独立内容的已指定入口主线、5原蘑菇、4危险区准确身份补齐 | 其余森林/山顶、其他可选分支和后续出口连接未覆盖，仍部分 |
| E05-R4 / W20 | 既有二维图/十二槽/1×2/100%保持，挑战依据和验收说明已实际登记 | D14刻度/评级未定；X与A→X→B未制作验证 |
| W21 | 正式入口、隔离试玩及已实现挥旗到达预设沿用，并验证三条连续主线 | 不自动实现新能力或D10正式解锁持久化，其他小关未全覆盖 |

第二阶段仍不整体签收，第三阶段不启动；B03、字体保护、本地退出修正沿用适用证据。
