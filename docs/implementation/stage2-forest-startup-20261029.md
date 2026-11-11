# 森林试玩启动时序接续（2026-10-29）

本轮启动接线的限定复验通过，[汇总](evidence/stage2-forest-startup-20261029/summary.json)包含三份选定Editor回执、初次净空隔离检查和最终独立Windows Player回执。其范围是Loading保护、接受进入后的取消清理、动态起点首次进入/保存继续/实际跳离、菜单清理及退出；完整森林主路线另见[实际路线记录](stage2-forest-main-routes-20261029.md)，不互相替代。

## 工作区和保护

固定Unity实例Windward@14c64878d656e2e5，实际根C:/Users/wuyu/My/Windward，Unity6000.5.4f1。起始与收尾均为干净B02Candidate。改前在.utmp/stage2-forest-startup-20261029保存14540份基线、既有脏工作区源码/字体/ProjectSettings字节及Git状态，未从Git回退已有修改。

新资源只位于ForestStartup20261029诊断目录；旧独立内容、六节点图、原正式三关和所有旧原始证据保持。本轮没有再次盘点整关来代替独立小关验收。

## 负例和三处项目修正

[原动态起点复现](evidence/stage2-forest-startup-20261029/dynamic-525e8387282e473384911721a3ef186c/result.json)在Bounce原平台局部起点(114.5,69.66)记录：

- t5.816秒：玩家Running、WindwardLife已绑定，但产品Clock仍Loading，健康100/平台Ready。
- t6.202秒平台Hidden；t6.343健康0/life.dead，仍Loading，DeathImpulses0/IsDying=false。
- t7.004才Playing，首次试玩就绪时已经死亡。

正式Scope已开始玩家，而产品仍等进入过渡及初次保存；Loading阶段拒绝死亡计数，使提前死亡无法交给正常产品恢复。保留原负例，未忽略伤害、强开占位碰撞或移动运行玩家。

1. WindwardFlowModule复用公共PlayerModule.Pause凭证。在正常进入事务的Life绑定时取得本次_entryPause，冻结玩家FSM/物理和世界时间；进入/初次保存finally只释放自己的凭证。Framework Abort和Module Reset同样释放，异步回调仍受OwnsSession约束。已有restart暂停路径保持。
2. WindwardLevelAuthoringAdapter在停止时取消本请求，先等待已接受的正式进入事务结束，再ShutdownFrameworkAsync。第一份取消曾出现“所有权清理失败”，其回执保持；不能只把“取消请求已观察到”当清理通过。
3. CollapsingPlatform2D初次启用在同步物理后按原Occupants掩码判定净空：空场立即Ready，占位仍WaitingForClearance。原来只等下一次FixedUpdate，继续加载时世界暂停、玩家先占局部动态起点，可能没有初始支撑。后续Counting/Hidden/Waiting恢复及RequestReset占位保护保持原逻辑。

没有新增全局Manager、命中系统、能力、机关或正式解锁持久化。载具受风范围实验经对照推翻后已完全撤销，WindwardCarrierMotion与本轮基线字节相同。

## 选定通过证据

| 用例 | 实际结果 | 回执 |
| --- | --- | --- |
| Dynamic | 首次Ready健康100/死亡0；真实跳离到原静态地面；原平台Counting→Hidden→WaitingForClearance→Ready完整周期 | [Editor](evidence/stage2-forest-startup-20261029/dynamic-53d3d3cebdc542ad9f06a0d3b85d9601/result.json) |
| Static | 原静态入口正常就绪及站稳，健康100；正常清理 | [Editor](evidence/stage2-forest-startup-20261029/static-44856ad97fbc4d82b3f147dd54a79c9e/result.json) |
| Cancel | Loading暂停仍持有时请求停止；排空接受事务后正常结束，LastError=null/timeScale1/干净B02 | [Editor](evidence/stage2-forest-startup-20261029/cancel-8c90ae1d73664b2088812b9ad271b45d/result.json) |
| 初次净空 | 原Layer8占位夹具：空场Ready，有占位Waiting且实体关闭，移除后恢复Ready | [隔离检查](evidence/stage2-forest-startup-20261029/clearance-isolated-r2.json) |
| Windows Player | 动态起点首次进入和保存继续均正常站在平台上，实际按键跳离后健康存活/死亡0；同一run、每个Gameplay内身份保持，最多1玩家；Menu玩家0/退出0 | [最终Player](evidence/stage2-forest-startup-20261029/player-8058841b6b0c4c40899ac4d59b9e37fb/summary.json) |

三个Editor结果都结合各自cleanup.json判定。早期修复观察结束仍在复生、首个取消清理失败、Native输入命令往返延迟/继续时无支撑、R2首轮安全台阶高度断言过窄，以及首个错误Layer0隔离夹具均保留为未通过或无效夹具，不改原回执。最终Player的高度范围对应原相邻安全台阶且仍要求实际站稳、存活、零死亡和位置在危险区左侧。

## 构建、编译和收尾

新Windows构建位于Builds/Windows64/Stage2-ForestStartup-R2-20261029/Windward.exe，[构建报告](evidence/stage2-forest-startup-20261029/build-r2.json)为67.92秒、275.05MB、错误/警告0。显式构建14场景，不修改注册场景表；新的诊断Boot和配置不切换正式菜单路线。

Player使用新.utmp隔离根和现有开发输入邮箱，首次进入/保存返回/继续与真实虚拟键盘输入均落盘，原始trace另存gzip副本，进程退出0。继续操作允许正式离场/重新进入Gameplay，其玩家身份可更新；小关内部邻接的同一玩家要求由另三条主路线单独验证。

构建产生的两份已知字体写入及Input预加载项先另存，再从本轮原字节备份恢复，[R2恢复凭据](evidence/stage2-forest-startup-20261029/build-r2-side-effects-restored.json)全部true。两次错误字体路径导入诊断另存后纠正，真实路径资源存在且无脏标记。

C#每批主动经MCP请求编译，确认新程序集和域重载完成再读Console/Play。域重载查询失败或请求超时后，按30秒有界恢复，确认结果后才继续，没有重复提交未确认的编译，也未通过CLI或Editor.log替代验证。包空Editor asmdef诊断和MCP传输警告的原记录保留，未修改PackageCache。

[最终现场](evidence/stage2-forest-startup-20261029/final-editor-state.json)确认实际项目、非Play/Trial/编译/更新/清理、scriptCompilationFailed=false、无运行玩家/测试键盘、timeScale1、预加载数组0、字体/材质/图集无脏标记、干净B02。[最终Console](evidence/stage2-forest-startup-20261029/final-console.json)错误/警告0。当前Flow MVID为cacbb06c-afdd-4b45-b4c3-744e17e4a2ca，Entity为7519f468-8f9e-455c-9e98-ff276f192856，最终Editor为0fbeea4f-2c50-44ad-8d81-cb6e7b136459。

[最终保护](evidence/stage2-forest-startup-20261029/protection-final.json)逐字节核对14540份已有文件、34份包字体源及真实存储。未提交、推送、升级、部署或发布。

本轮不签收动态局部起点自然塌陷后的完整死亡/复生；此前该观察结束仍在复生的事实保持。完整主路线仅Editor，其他森林/山顶、逐关评级/X和W19—W21整体仍未完成，阶段3不启动。
