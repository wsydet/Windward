# 旧关卡重构执行 R1：现场保护、标准契约与画布缩放

日期：2026-10-31。工作目录：`C:\Users\wuyu\My\Windward`。本批从M0.01现场复核与M0.02保护开始，之后实际实施J02/J03并准备M1，没有把文档完成作为功能完成。

**本轮完成：M0.01—M0.05、J02、J03。当前：M0.06待本批长试玩授权，M1仍0/8；J09只完成官方同步前置。下一项：M0.06→M1.01/T01；编辑器下一项J04，真实接口先J05样板再J08。** 原M3暂缓保持，未启动任何Play、构建、Player、正式路线采用或存档迁移。

## 现场与保护

重新完整读取根规则、当前包验证/术语与活动模板术语、人工编译交接门槛、执行计划（起始37个M子项与J01—J09；收尾并行文档追加后为39项）、最新拼图制作规范和用户指定接续文档。历史32份独立内容、森林18房19边、原图/场景/GUID/存档和全部失败证据继续保留。

Git本批起点：main，145项未暂存修改、47项未暂存删除、20,712项未跟踪，无已暂存项。完整状态包含全部路径，保存在[起始Git清单](evidence/reconstruction-20261031-r1/git-status-before.txt)；`.utmp/reconstruction-20261031-r1/git-status-before.z`保留NUL格式，tracked/staged binary diff独立保存。`rg`在本机不可用，检索使用PowerShell/Python；没有据删除或未跟踪状态清理文件。

初次保护记录39,850份既有文件、47项原缺失记录，覆盖Git可见文件及既有`Library/PlayerFormalAcceptance`，约2.27GB指纹；489份本批源码/文档/身份/Skill维护源原字节已复制核对。后来发现Player API缺口时，先补该文件的原字节副本和哈希；官方同步前另保存完整发现目录。原字节根`.utmp/reconstruction-20261031-r1/before/`、完整指纹`protected-before.json`、发现目录`before-discovery/`。不是全Library或全磁盘备份，不把未落盘内存对象伪称字节备份。

绑定唯一`Windward@14c64878d656e2e5`并核对projectRoot；Unity6000.5.4f1。实际UPM为com.ember0.25.1，活动platformer-2d0.13.1/hash466b7434d6dc8bcf6fa55141b32ccc8f，deployedAt仍2026-10-31T08:26:20.5632546Z；无编辑身份或部署歧义。只加载原B02Candidate，场景/房间/图干净，无Prefab Stage、Play、Trial或清理，窗口未报告未保存更改。没有SaveAll/Discard，也没有重放旧部署、FormalAssembly或build-assets。

旧五项GUID冲突审阅/KeepChild证据保持历史范围。本批未生成或执行新部署/Apply计划；不能据当前身份记录、无部署歧义及Skill事务成功宣称全部部署消费验收完成。当前包、活动记录及旧基线均未改。

## 实际代码与配置

J02详见[契约v1](reconstruction-j02-contract-20261031.md)。新增`WindwardRoomPuzzleStandard`，明确40×23基础块、固定槽长、连续槽组范围、通行类型和显式几何版本。Definition/Opening/Port复用原身份与方向；Graph沿原连接校验加入标准/旧口混接及类型/槽数门禁。默认版本0保留旧公式，不批量修改32个房间。

[32房62口兼容映射](evidence/reconstruction-20261031-r1/j02-compatibility.json)给出原边界/区段/锚点/出生/触发与同原点v1目标，61口有目标锚点差异。此表仅计算差异，没有移动任何旧接口。原Wind/End两槽14米与v1竖向两槽约15.333米不相同，必须在J05形成具体真实样板影响方案；不以图形拉伸制造兼容。

J03增强原Board/Window：滚轮焦点缩放5%—200%、平移、加减、百分比、100%复位、定位选中、适应全部；定位保持比例，截图ScaleToFit。端口/图标位移使用父局部坐标，缩放后刷新线端。保留原圆点/连线，凹凸拼图、导入、影子、吸附和显式拼接事务仍归J04，尚未实现。

M0发现并修复两个实际前置问题：

- 首次主动编译暴露8个既有Player编辑器调用错误，集中于`PlayerEditorAccess`缺少AllowsWindow/CurrentVersion/RequireSession及DrawUnavailable重载。对照当前0.25.1随包platformer-2d源码，仅补齐该单文件接口和原模块/扩展边界，保留模块登记；没有部署其他模板文件。
- 扩展配置仍绑定0.13.0，活动部署已是0.13.1，官方Resolve只允许Core，guard无所有权。审阅[官方预览](evidence/reconstruction-20261031-r1/extension-rebind-preview.json)后，用`EmberExtensionProject.CreateConfiguration/Save`官方事务重绑原authoring/trial组合，原扩展hash不变，不增开FSM或room-graph。事务同步四项关卡Skill与当前项目Skill；[最终身份](evidence/reconstruction-20261031-r1/identity-final.json)为guard=null、预览HasChanges=false/Errors空，四个玩家Skill仍不存在。维护源/catalog没有修改，没有手工复制发现正文或伪造hash。J09的创建器新规消费、构建/人工和整体收束仍未完成。

## 编译与实际验证

每批C#修改均经MCP主动请求。R1完成09:01:29.4020458Z但编译失败，8项原错误保留；R2完成09:02:34.0641113Z，加载新程序集，Console有本批ITransform.position弃用警告。改用resolvedStyle.translate后主动提交R3，完成UTC **09:07:04.867891Z**；Runtime MVID **c6de98cf-8520-464c-b105-47212015d176**，Editor **7fbdfafb-2750-4d1c-a557-3860b118e23c**，确认非编译/非更新/scriptCompilationFailed=false后读取Console为0条。编译/域重载断连和单次Console ping失败按30秒有界恢复，未重复提交结果未明的编译；没有Editor.log/BatchMode/dotnet替代。最后编译后未再修改C#。

| 层次 | 本批实际结果 | 不能据此宣布 |
| --- | --- | --- |
| J02编辑期 | [20项通过](evidence/reconstruction-20261031-r1/j02-checks-r4.json)：六整数版型、跨基础块连续两槽同长、单Opening身份、错范围/未分类/混接/错误通行方向/非有限触发拒绝、三主题旧图兼容 | 真实接口规范化、通行或人工体验通过 |
| J03附着UI | [36项通过](evidence/reconstruction-20261031-r1/j03-checks.json)：池化滚轮事件、焦点误差<1像素、25%/100%/200%各84端口中心/命中、1×3比例、定位/复位/适应18房、截图等比、拖动回调坐标与原图保持 | 用户鼠标/触控板体验或J04拼图交互完成 |
| M0.03 | [6请求/5冻结入口通过](evidence/reconstruction-20261031-r1/m0-entry-preflight-r4.json)，五组真实CreateEntry、原低检查点、F/FW/Ready/Spent/诊断初态重新核对 | 原M1真实输入、物理接触、实际通行或恢复通过 |
| M0.04 | [观察回调编译通过但未调用](evidence/reconstruction-20261031-r1/m0-observer-preparation-r3.json)，准备虚拟键盘实际输入、10Hz只读采样、会话/玩家断言、输入截止和120秒正式Stop边界 | 已经建立运行隔离库或已经尝试真实输入 |
| Play/构建/人工 | 本批均未启动 | M1、M3、E/W新增运行或人工签收 |

编辑检查都使用内存副本或正式只读验证入口，未创建新业务房间/场景。UI夹具初版缺扩展方法导入、临时窗口布局不可用、初始定位时序、克隆dirty假设和异步布局前读拖动位置等失败保留为`j03-checks-r1…r6-failure.json`及对应`.utmp/check-j03*.txt`；修订后同一受影响范围通过，未删失败或放宽产品接口规则。拖动误差包含DPI取整，最大小于1图坐标单位；端口中心误差最大约0.00049屏幕坐标。观察器初版委托类型不符的编译失败也保留，最终仅编译未挂接。

## M1准备与下一编号

[冻结矩阵](evidence/reconstruction-20261031-r1/m1-matrix.json)包含T01—T08，T08默认/低检查点分列。预计30—60分钟，低帧、F路线操控和失败定位可能延长；达到边界先报告，不自动扩大为全图。正式入口沿原`WindwardRoomGraphWindow.Start(level, checkpointId)`，每次在Init前取得新的绝对`Library/PlayerFormalAcceptance/<guid>`并记录；本批没有复用或写入历史隔离库。

实际输入观察脚本在`.utmp/reconstruction-20261031-r1/attach-observer-r3.txt`，不调用Grant/Cross/TryUnlock、瞬移、Health写入或调整挥旗次数/CD。命令通过`SessionState`的`Windward.Reconstruction.R1.Command`和Deadline提交，键名复用真实Input System；输入截止自动释放。短步骤25秒、Ready55秒、观察段120秒、停止清理60秒。使用前先实际Ready、核对新存储根，结束还原actions.devices、移除本次键盘，正式Stop并等待Play/Active/IsCleaning=false及原B02恢复。真实危险区接触/死亡、完整恢复、实际输入与通行、人工体验分列记录。

T03—T07必须沿真实接触解锁的同一会话；AfterDiagnostic与普通FW Single只补诊断。正式前序授旗仍未接线；F隔离初态不冒充正式资格。保存继续/新轮/旧档仍按M2/M7矩阵处理，本批不启动。M3原25项暂缓保持；没有把新计划视为解除暂缓。

下一编号是M0.06：取得本批长试玩授权后才运行M1.01/T01。编辑器可接J04（依赖本批J02/J03），接口几何先J05真实样板，J05及受影响J06/J07未通过前不扩J08。评级D14、正式授旗、延迟缓存、按轴镜头、构建/人工、正式采用准备均未完成，不静默跳项。

## 逐文件回退

先保留后续修改，比较本批before、当前及[最终变更哈希清单](evidence/reconstruction-20261031-r1/protection-final.json)，仅反向合并本批差异。绝不使用Git HEAD或整目录覆盖本批开始前的用户工作区。

| 文件 | 本批回退步骤 |
| --- | --- |
| `Assets/Game/Module/WindwardFlow/WindwardRoomDefinition.cs` | 对照before同路径撤几何版本/通行类型字段与v1校验，保留其他既有能力/入口字段；若后续有v1资产先审引用 |
| `Assets/Game/Module/WindwardFlow/WindwardRoomGraph.cs` | 对照before撤OpeningProblem内标准契约调用，保留原宽口、能力与连接校验 |
| `Assets/Game/Module/WindwardFlow/WindwardRoomPuzzleStandard.cs`及meta | 新增；先核对后续引用并保留证据，再移入项目内明确归档位置；不能在其他文件仍引用时直接移除 |
| `Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomBoard.cs` | 对照before撤缩放/定位/适应全部和坐标换算差异，不撤其他端口/宽口历史功能 |
| `Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomGraphWindow.cs` | 对照before撤第二行视图工具及文字/事件接线；保留旧试玩、创建与其他UI |
| `Assets/Game/Module/Player/Editor/PlayerEditorAccess.cs` | before同路径保存原字节；恢复会重新暴露本批发现的8个缺失接口编译错误，必须同时审阅调用方，不能把“恢复旧字节”称为可编译状态 |
| `ProjectSettings/EmberExtensions.json`、`.agents/ember-ai-skills.json`及五项发现副本 | before及before-discovery供审阅；恢复走匹配当前正式身份的官方预览/事务，不直接拿旧0.13.0绑定或旧安装记录覆盖0.13.1，不手工伪造副本/hash；保留官方事务备份 |
| 执行计划、阶段2主工作文档、progress-closeout | 从before同路径只撤本批顶部入口和对应M/J台账更新，保留原证据与后来结果 |
| 本批两份新文档和证据 | 需要撤导航时先保留后续引用；失败/原始检查/哈希/隔离库不作为清理对象 |

涉及代码回退后必须主动MCP编译、确认本轮新程序集和Console，再按直接受影响范围预检。没有本批场景/资源身份修改需要回退。最终保护检查范围、实际差异及未覆盖以机器清单为准，不以一句“全部不变”代替。

最终保护：39,838份既有文件字节保持，10份本批既有变更均为预期，另2份并行文档变更已查明并保留，无额外缺失/恢复或未解释变化；32内容场景、既有资源/meta/GUID、所有既有隔离库和47项原缺失记录保持。全量路径/变更哈希/新增文件见protection-final.json。本批J02首轮16项与最终R4 20项分别保留，J03 36项适用于未再改变的Board/Window。

并行文档追补：保护终检发现拼图规范和原拼图文档回执由`.utmp/room-creation-guides-20261031-171530/`对应文档批次追加，原字节备份哈希与本批起点完全一致。新增J08-a—c（创建前可变入口/出口列表、白色留空区、编辑中改尺寸/接口）、M4.04必要连接关和M6.05最终可试玩候选均已阅读并保留；状态仍待开始，M7按新增文档为后续可选采用准备，不提前执行。见[并行变化记录](evidence/reconstruction-20261031-r1/concurrent-doc-changes.json)。回退R1时必须保留计划第0.4/0.5节、新子项和这两份文档的追加；不能用本批起点整文件覆盖。
