# Travel 原上口与两条完整路线接续 · 2026-10-30

本轮沿用已明确授权的Travel/Crossroad范围，先按尺寸外围接口规则接回原上口，再完成Travel正式下口→原左上支撑及Crossroad连续接入的两条完整路线。原十四、West十六、尺寸修订候选与已通过/失败证据保留；不扩森林其他节点、山顶、评级、X、第三阶段能力或历史原生退出异常调查。

## 保护与新候选

起始22557个文件SHA256、WindwardFlow自有C#副本、20份项目字体、起始脏ProjectSettings与git状态保存在`.utmp/stage2-travel-upper-20261030`。Unity现场确认目标为`C:/Users/wuyu/My/Windward`，非Play/编译/更新、原B02未脏。

新目录`Assets/Game/Development/Windward/LevelAuthoring/ForestTravelUpper20261030`：只复制Crossroad与Travel两份内容、描述及新正式Host/Boot；其余14份已通过内容与描述按GUID只读复用，roomId/检查点/拾取身份保持。新图16节点、16双向连接、192份Trial/Config/Level。逐帧分步创建以保留编译/导入期间的接续索引，不重复提交已受理制作请求。

| 接口 | 实际规范化及范围 |
| --- | --- |
| 新C.Left/4 ↔ T.Right/0 | 原上口(203,146.25)；C左侧unit1固定段[143.25,149.25]，T右段[133.125,148.875]；均三等分取中点，1×3真实触发；出生C(204.5,145.66)、T(201.5,145.66)，均为原地面 |
| 原C.Left/6 ↔ T.Right/1→Right/2 | 原下口(203,135.75)、出生C(208.5,136.66)/T(201,134.66)及1×6触发保持；只在新T描述/场景Portal/图/预设显式迁移编号 |

不是逐槽任意锚点例外；仍每个外围单元边三等分，C为1×3/24槽、T为1×1/12槽。原镜头、Grid/Anchor/碰撞、Prefab、危险区和检查点不挪动。[完整非端口场景文本对照](evidence/stage2-travel-upper-20261030/content-nonportal-proof.json)确认两场景除Portal GO/组件及其根列表外完全相同；C实际Portal5→6，T1→2。[制作回执](evidence/stage2-travel-upper-20261030/builder-complete.json)。

## 图界面修正与验证

用户截图指出四边相对边距不一致，连线没有落到圆点。排查确认：旧布局把Node名义尺寸用于带padding的内框；内缩端口上的线段被节点底色遮住；GraphView默认输入端口的中心还落在命中区域外。上一轮只检查可见/点选，不能代替这轮几何和拖线验证。

可见框现在明确为270×270屏幕单元，外围槽网按槽位身份等分显示，圆点中心位于统一的框边描线；实际世界锚点独立保留在侧栏/提示和Graph.Validate校验，不把图对齐算作物理通行。图仍固定100%，截图等比，排版不写游戏世界坐标。端口实际绘制中心、连线锚点与16×16命中区域一致；框外命中仍拒绝，双向槽拖线时提升兼容方向的接入目标。

- [几何首轮](evidence/stage2-travel-upper-20261030/ui-geometry-r1.json)如实保留DPI下内部图形中心偏差0.4715的失败；修订后[拖线后的几何](evidence/stage2-travel-upper-20261030/ui-geometry-after-drag.json)16节点210槽全部覆盖，槽位/图形中心/线端误差均0，比例1。
- [首次拖线失败](evidence/stage2-travel-upper-20261030/ui-drag-r1-failed.json)记录输入端口local(16,8)不在默认命中区，连接仍14；[真实拖线复验](evidence/stage2-travel-upper-20261030/ui-drag-r3.json)经EditorWindow MouseDown/Drag/Up后14→15、圆心可命中且框外拒绝。使用内存图/描述副本，已清除临时Undo并释放，不修改旧图数据。
- 首次错误调用GraphView内部ForceUpdateEdgeControl、弃用transform接口及resolvedStyle类型误用均已修复；用公开UpdateEdgeControl、style.translate及当前实际Vector3读值。原始首轮Console保留，不修PackageCache里的既有空Editor asmdef诊断。最终UI主动MCP编译/加载MVID0813d2ef，随后Console错误/警告0；完整观察器编译/加载MVIDdf9c38f6，非编译/更新、scriptCompilationFailed=false且Console错误/警告0后才启动Play。

## 当前实际验收

[24相关入口及原Travel检查点预检](evidence/stage2-travel-upper-20261030/preflight-r1.json)错误0，192份冻结计划捕获校验通过。新Host与预设继续用认可Scheme和正式生命周期，不重复创建玩家/全局服务；测试状态不按关卡要求自动授予。

`editor-927c2b376c8d4527896a0efe1db84aec`：选定12项全部通过，包括两上口六种挥旗状态、Upper-C-T/Upper-T-C真实往返、原下口C-T、Save-T、Death-T及Cancel。C起步的上口往返保留初始恢复租约及其邻居集合；T起步的往返实际6场景增载及4卸载，回到T+C。未伪造Checkpoint切换以凑卸载。旧Crossroad自身检查点死亡恢复仍未覆盖。

完整单关R1 `editor-54fa114f63fa4c15a8b513295bb6c343`：正式下口正常越台阶→原螳螂真实登乘→原上弹蘑菇实际承载弹射已发生，未中途传送或重启；离开过早，挥旗后到左壁时高度不足，最终命中原`forest/1706781410/danger-9159914072777334422`，deathImpulses=1，严格失败。最大Y146.329不能代替原左上支撑到达。原回执/驱动与清理保留。

R2真实输入落点提前踩上螳螂，第一阵风高于载具体，未触发原蘑菇，有限等待失败且无死亡/恢复；R3增加原静态支撑的高度/归属/停稳判定。`editor-930f87e7664942b7bc90a53c7bae9c46` 的T-MainSingle通过，终点(166.599,144.640)站稳、同一玩家/会话、真实登乘与原蘑菇载具弹射、死亡/恢复/镜头错误0。

R3组合`editor-5f007ed17bb04380a773f69896da2bdf`已连续跨关/登乘/弹射，但原载具停在X179.215而未到观察器178.8阈值，有限等待失败，无死亡/恢复。R4仅将真实输入离开条件改为X<179.5；主动MCP编译确认新Editor MVID32119a06、非编译/更新及Console0后，选定两条完整路线复验。所有失败/驱动/清理保留，不改Scheme、机关、地形或危险区。新Windows与限定Player尚待执行。

## E/W实际状态

E05-R1/R3及W19保持原三主题部分覆盖、16节点仍是候选而非最终数量；E05-R2本轮原上口独立内容/接线/预检及12项限定运行通过，两完整路线R5已通过；E05-R4/W20图边位/连线命中增量已验证，评级/X未做；W21及阶段2不签收。原West31/33、尺寸修订9/9与旧构建各保持其历史覆盖，不将本轮局部通过改写为旧版本全通过。

R4 `editor-1340e50693af4de6bcbb69f35008ab80`两次完整路线均在原左侧危险区失败，真实转身输入等待期间的多FixedUpdate使空中挥旗高度不足；不计通过。R5将挥旗窗口前移1米并确认实际Facing后发出输入，主动编译/加载MVIDcd366bf6、Console0后复验。组合路线已通过，终点(166.607,144.640)、死亡/恢复0、crossings=1、LoadCount=6/UnloadCount=4；同版单关复验仍进行中。

最终R5 `editor-b55f415486ac46d3a2a555701e4707a0` 两条完整路线均通过，单关终点(166.603,144.640)、组合终点(166.607,144.640)，均实际Ground；maxPlayers=1、cameraMismatch/deathImpulses/recoveries=0。组合连续穿过正式下口，crossings=1、LoadCount=6/UnloadCount=4；同Run/Player/唯一音乐所有者，真实登乘及原Up蘑菇承载弹射。两项正式Stop后B02未脏、trial/cleaning均false；旧West31/33历史未改写。R1—R4失败证据仍保留。

## 构建、Player与还原

新独立Windows Development构建 `Builds/Windows64/Stage2-TravelUpper-R1-20261030/Windward.exe` 成功39.61秒/219.12MB/0错误0警告，24显式场景清单不改正式BuildSettings；Boot仅新候选指向Travel上口Adjacent Ready。[构建回执](evidence/stage2-travel-upper-20261030/build-r1-result.json)。

限定隔离Player `player-a81d1a0615cc44b1b82b7e339990ce8a`：Travel上口→Crossroad上口→Travel、2→6→2内容集合、唯一玩家、同Run保存继续、菜单0玩家、原危险区未触发、错误0、正常退出0均通过；这是上口与正式继续的限定覆盖，完整载具路线为Editor验证，不能记为Player全路线/危险区验收。隐藏窗口截图不作视觉证据。[Player回执](evidence/stage2-travel-upper-20261030/player-a81d1a0615cc44b1b82b7e339990ce8a/summary.json)。

构建字体钩子已自动还原两份项目字体；本轮脚本验证后只还原已知preloadedAssets副作用，恢复起始脏ProjectSettings精确字节，无其他设置覆盖。[还原回执](evidence/stage2-travel-upper-20261030/build-side-effects-restored.json)。

最终截图检查发现GraphView默认node-border内联overflow=Hidden优先于样式表Visible，圆点外半圈被裁切；已显式设mainContainer.style.overflow=Visible，仅Editor显示改动，等待最终编译/几何/像素核验，不更改已构建的运行时程序集。首轮局部截图保留。

## 最终交付状态

本组选定[14/14最终汇总](evidence/stage2-travel-upper-20261030/selected-final.json)通过（12接口/生命周期项+同版两完整路线），不覆盖本组范围外机制。UI最终主动编译/域重载加载MVID66913174、scriptCompilationFailed=false；运行时MVID仍8737e20c，与新构建一致。Console保留6条既有框架空Editor asmdef诊断，未声称Console全空，未改包；无本轮C#编译错误。[最终Unity/字体现场](evidence/stage2-travel-upper-20261030/editor-final.json)。

[新图最终几何](evidence/stage2-travel-upper-20261030/ui-geometry-final.json)16节点210槽，270×整数单元，scale=1，槽位最大误差0.000008、圆心0.000016、连线端0。显式取消框的默认内联裁剪后，[Travel完整节点局部捕获](evidence/stage2-travel-upper-20261030/ui-travel-complete-node.png)已逐像素查看，四边圆点完整、上下两连接落圆心；长关其余部分通过平移浏览，未缩图。图待验文字为复制来源的历史制作说明，正式签收以本组回执及主工作文档为准。

[保护核对](evidence/stage2-travel-upper-20261030/protection-final.json)：起始22557文件中只有4份自有C#/1份USS及3份文档产生本轮授权变更，unexpectedChanges=0，旧候选/旧证据变化0，20项目字体/34包字体变化0，真实存储未变，起始脏ProjectSettings精确恢复。B02未脏、Play/trial=false、runInBackground恢复false。未提交、推送或发布；原生退出异常保持历史独立记录。

E05-R2本轮Travel上口和两条完整路线已完成定向验收；E05-R1/R3及W19原三主题仍部分覆盖，E05-R4/W20图边位增量通过、评级/X未做，W21及阶段2整体仍未签收。后续按存量森林邻接扩展，再覆盖山顶独立小关及接口规范化，不启动第三阶段新能力。
