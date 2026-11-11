# M2.02 R2准备：回落分支修正与F02局部可达性诊断

2026-11-01。接续[第一批3次实际失败](forest-m2-02-run-20261101.md)，不重启M0/M1、不删除原失败、不追加旧批第4次。用户本轮“继续”用于接续核对和输入准备；本轮未启动Play、未创建新的隔离库或新运行授权记录。M2.02仍失败待修，M0 6/6、M1 8/8、M2 1/6、J3/9保持，M3暂缓。

## 已查明的输入与几何关系

本轮在唯一Windward@14c64878d656e2e5中只读加载原BrokenRoad/JumpMushroom内容，导出真实Composite多边形、Box、单向体和场景归属，随后关闭本轮打开的场景并恢复原B02Candidate；两内容场景读后未脏，未保存或移动对象。[原始geometry.json](evidence/forest-m2-02-upper-preparation-r2-20261101/geometry.json)含完整坐标与启用/trigger/effector状态，非实体视觉层与禁用对象不得计作支撑。

![原碰撞轮廓与第三次实际轨迹](evidence/forest-m2-02-upper-preparation-r2-20261101/geometry-and-trace.png)

| 对象/条件 | 当前事实 | 影响 |
|---|---|---|
| 原中间高台 | 顶面y=10.75、实体x约33—36；玩家1×1.75，站立位置约y=11.64 | 第三次最高y=11.463997，差约0.176；未到高台顶上，不能按位置接近判落脚 |
| 原上检查点侧 | 默认/原CP位置(26,12.66)，实际地面站立约12.64 | 可独立诊断上口，不冒充原低点全路线 |
| 入口下最高原支撑台阶 | 顶面y=12.75、x约23—25；候选站立(24,13.64) | 需实际普通跳登阶确认，不在Play设置位置 |
| F02原Top/0 | anchor=(26.666666,20.75)，requireWholeBodyCrossing=true | 按玩家半高0.875，整身跨界的参考位置需y>21.645；触发器重叠或头部越界均不足 |
| 当前补正 | JumpCorrection=false、StepCorrection=false | 不能假设差一点高度会自动上台；不启用补正来迁就测试 |

三个候选点(26,12.64)/(24,13.64)/(35,11.64)经现有CheckPoint得到无阻挡/无危险/有静态支撑，见[supports-and-portal.json](evidence/forest-m2-02-upper-preparation-r2-20261101/supports-and-portal.json)。这只是静态落脚候选，不包括实际碰撞接触、临时忽略租约、跨口和回返的运行证明。

源策略与实际配置见[motion-config.json](evidence/forest-m2-02-upper-preparation-r2-20261101/motion-config.json)、[body-and-policy.json](evidence/forest-m2-02-upper-preparation-r2-20261101/body-and-policy.json)。当前OrdinaryJump独立策略已启用，实际采用14恒速保持/120上升重力/顶点60，不能用Feel旧LaunchSpeed15.6或EstimatedHeight4.134557当本轮普通跳策略。旗自动回弹为14、零重力保持后120/低速60，风接收器仅提交水平AddVelocity。

按连续理想运动估算，完整普通跳约4.1875米、旗自动回弹附加约1.8542米，合计约6.0417米；最高原支撑的理想站立点到整身跨口约需8.02米，预算差约1.98米。公式与限制见[height-budget.json](evidence/forest-m2-02-upper-preparation-r2-20261101/height-budget.json)。**这不是运行上界证明**：未覆盖物理离散、碰撞顺序、输入边沿及所有合法动作组合。它表明应先直接诊断F02，而不是继续从低点随机重放整条九边；不能据此将整个F分区判无解或直接增加W。

## 回落分支已修正，效果尚未运行

保存新的[input-broken-r4-prepared.cs.txt](evidence/forest-m2-02-upper-preparation-r2-20261101/input-broken-r4-prepared.cs.txt)，只作为后续原低点连续路线的输入候选：

1. 保留第三次已实测的前两原塌陷普通跳。
2. 高台判据收紧为原高台范围内实际ground且y≈11.64，不再用笼统y>9。
3. 高台未到、实际回落第一/第二原平台时立即记录分支并释放Space，回调本帧返回，保证不会在同帧重新按Space吞掉释放边沿；至少0.08游戏秒后才提交新普通跳。
4. 回落只允许接续一次，第二次回落即保存失败并正式Stop；不在Counting平台上继续等高台条件，也不无限循环。

此源已在Unity MCP中构造未执行delegate做编译检查，未装配回调/输入；它没有修改Assets源码。修正只处理已知输入分支缺失，不证明从第二平台直接上高台可行，也不以修正源存在签收M2.02。

## 新的F02局部诊断入口与可审查执行源

经当前官方guard=null，通过WindwardRoomProduction.CreateTrialPreset创建独立`ForestAbilityMigration20261031/Trials/BrokenRoad_F02_Adjacent_Ready_R220261101/{Level,Config,Trial}.asset`。新LevelId为`windward-migration-3f85c09067b1467db15f6bdaec06bccb`，复用原BrokenRoad/图/内容，Profile F、Adjacent Ready1/health100、无after/事件种子，原五入口、原低点相邻预设及所有场景不改。见[diagnostic-preset.json](evidence/forest-m2-02-upper-preparation-r2-20261101/diagnostic-preset.json)。

正式原检查点为`forest/427226069/checkpoint-9025530827235013759`，真实请求解析到(26,12.66)。[编辑期预检](evidence/forest-m2-02-upper-preparation-r2-20261101/preflight.json)passed=true/issues=[]，实际CreateEntry成功并释放，图依赖仍d3676f07202984d3f923b7c3dc4553ee。此入口明确标为局部诊断，不冒充FirstStep低点连续路线或正式授旗资格。

本批只准备以下新范围，不执行：

| 新用例 | 实际输入/断言 | 如何解释结果 |
|---|---|---|
| checkpoint-air | 原上CP正式进入，原平面内实际定位/制动，普通竖跳接一次空中旗；记录身体上下缘、峰值、实际动作、F、资源、接触/跨口 | 建立原CP起跳基线；未跨口不能单独证明所有F解法不可通 |
| highest-air | 同一原CP入口，实际普通跳到原更高台阶，ground与y≈13.64成立后，再竖跳接一次空中旗 | 将最高原合法支撑纳入诊断；若登阶失败只记输入/落脚失败，不拿低处峰值替代 |
| ground-window | 同样实际登阶，再请求J，并在原ActionElapsed窗口提交新的Space；记录FlagJumpCount | FlagJumpCount未增加视为时序未命中，不解释为该动作的高度上限；命中后测原地面旗跳分支，不更改窗口/参数 |

已保存可复现的[f02-start.cs.txt](evidence/forest-m2-02-upper-preparation-r2-20261101/f02-start.cs.txt)、[f02-attach.cs.txt](evidence/forest-m2-02-upper-preparation-r2-20261101/f02-attach.cs.txt)、[f02-cleanup.cs.txt](evidence/forest-m2-02-upper-preparation-r2-20261101/f02-cleanup.cs.txt)。全部仅构造delegate编译检查，见[最终仅编译记录](evidence/forest-m2-02-upper-preparation-r2-20261101/snippets-compile-final.json)，executed=false，未创建键盘、未调用Start/Play或修改存储；初版检查也保留。最终输入源额外记录真实接触点/法线与两侧Collider场景归属，避免只按射线或峰值解释碰顶。

启动源要求新的`authorization.json`明确scope=M2.02-F02-R2且approved=true；本轮不生成它。每用例新GUID证据目录、正式模块Init前新隔离库，Ready后核对本地F/零事件与隔离绝对路径才建立本次键盘。记录request/entry/inputs/stages/frames/crossings/result及独立cleanup。输入回调仅真实设备事件和读取，禁止写运动、Powers、生命、机关或直接Cross；终态注明wholeRoutePassed=false。

新批次预计15—25分钟，主要含3次Play域重载/入口恢复，每例实际输入最多30秒；最多3个用例/25分钟，先到即停，不重复失败用例或追加第4次。Ready等待最多300秒，启动结果不明先核对，不重发；连接按当前30秒/最多10次恢复，无法就绪正式Stop并保留入口失败。本批若将来获授权，操作方逐例在finally正式Stop，等待Trial/authoring/storage清理完成，执行cleanup源对账原场景/设置/本次键盘归零；未有成功cleanup不记有效结果。

目的仅是区分F02实体净空/动作预算、原地面旗跳分支与输入未命中。若证据支持当前F确实缺少可达支撑，则先给出具体局部接口/落脚方案和受影响映射，遵守J05样板前置；不提前套W、不搬动场景、降低整身跨口判据或批量改J08存量。局部诊断通过也仍须重新从原低点补连续M2.02，不能拼接局部结果签收父项。

## 保护、编译边界与回退

本轮开始指纹含40,678路径，见同目录before.json/git-before.txt；三份台账原字节位于`.utmp/m2-02-upper-preparation-r2-20261101/before/`。新诊断预设通过MCP资产刷新；无Assets C#/asmdef修改，未产生新Unity程序集编译需求。已加载Runtime58d1f6b2-b60b-4ef4-be30-f21df26c1bc3、Editor46c3c6d4-7907-41e2-a01b-368138898b32保持；仅编译输入文本不代替Unity源码编译或实际运行。

回退只对照本批before撤三份台账的新导航；新诊断预设/对应文件夹meta在核对引用后成组归档，不删除原房间/场景或改原GUID。新输入源、几何和预算/失败分析原处保留，若归档也不覆盖旧证据。原M1、第一批三次M2结果、21个新库文件及所有更旧存档继续保留。没有SaveAll、Discard、恢复HEAD、升级/部署、构建、提交/推送/发布或正式采用。

当前：M2.02失败待修，R2定向诊断准备完成、未运行；M2仍1/6，下一仍M2.02/F02局部诊断的新批次授权。M3及其原25项不解除暂缓，J05/J08/J06/J07不因本轮静态检查或图示完成。

最终[保护核对](evidence/forest-m2-02-upper-preparation-r2-20261101/protection-final.json)：40,628既有路径字节未变，原47缺失仍缺失，仅三份既有台账文档修改；76冻结文件、106字体与全部既有隔离库存档保持。新增诊断资产/meta及准备源、图示/证据见[new-file-inventory.json](evidence/forest-m2-02-upper-preparation-r2-20261101/new-file-inventory.json)。最终[live-final.json](evidence/forest-m2-02-upper-preparation-r2-20261101/live-final.json)为原B02干净，Play/Trial/编译/更新/失败/authoring与storage清理均false，M1/M2 idle、无Player会话、图/18房无脏标记、无本批测试键盘，原3个progression设备保留；[Console](evidence/forest-m2-02-upper-preparation-r2-20261101/console-final.json)错误/警告0，未生成新authorization.json。fps/background仍60/true，历史R3最初pacing值不能证明精确恢复的限制不变。
