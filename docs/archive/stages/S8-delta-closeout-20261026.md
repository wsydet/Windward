> **历史用途与当前入口校正 · 2026-11-11**
> 07包仅是当时本地构建和有限核心增量通过，不是当前32房产物。Builds展开目录已按批准范围清理，复现先读构建清理执行回执及档案索引，不能直接执行本页旧启动命令。完整A01—A19/手柄等限制仍保留。
> 当前操作见[规范与操作入口](../../implementation/current-workflows.md)，阶段结论/待办见[历史对账](../../implementation/stage-history-and-open-items.md)。下方原文完整保留，原“当前/下一步/等待”仅表示记录时点。

# S8 收束与后续接续（2026-10-26）

本轮已完成本地Windows64构建及与S8新增表现直接相关的核心增量检查，修复了正式场景漏打包、空中重按重复起跳声、编辑结束误播落地声。用户最后明确后续UI会替换，停止UI功能及排版扩展验证；以能打包与核心功能无新增回归为当前交付范围。本次S8按用户缩小后的“本地构建＋核心自动增量”范围收束。完整A01—A19未执行、S8全量签收未作出，手柄仍暂缓；这些限制不作为继续扩大本轮UI或全量测试的指令。

## 当前产物

`C:\Users\wuyu\My\Windward\Builds\Windows64\S8-20261026-07-DeltaFixed\Windward.exe`

Windows64 Development包，FrameworkScene启动；必须保留exe所在完整目录。任务build-a18702b52f，88.70秒，263151744字节约250.96MiB，BuildReport Succeeded、0错误／0警告。[报告](../../implementation/evidence/s8-delta07-build-20261026.json)、[二进制摘要](../../implementation/evidence/s8-delta07-binaries-20261026.json)。[隔离启动脚本](../../../Tools/Start-WindwardS8Prepared.ps1)已指向07，默认无自动输入。

每次打包明确传入Framework／Gameplay／Main／Settings／prologue／forest／summit七场景，不依赖会被框架重载覆盖的全局列表。07独立Player实际回读7场景，并通过正式新游戏进入序章。专用公开BuildProfile的overrideGlobalScenes和7场景在最后域重载后仍成立。详见[框架场景交接](../../implementation/S8-build-scenes-framework-handoff-20261026.md)。03号过程文档关于“包含正式三关”的旧结论撤回：未有该包正式入口成功证据，全局场景列表后来被确认会丢失三关。过期过程说明合并至本文件，历史构建、失败与原始证据继续保留。

## 本轮修复

- 场景漏打包：04号真实首败找不到序章。采用显式场景参数及Unity公开专用Profile，06／07实际入口成功；未改框架。
- 空中重复按Space误触发Jump声音／灰尘：表现层改为读取实际接受的普通／墙跳飞行阶段，不再按每次按键触发。07一次真实起跳、空中重按仍保持Jump=1，实际仅一个Jump音源。
- 编辑关闭后误播Land：只有公开地面传感器确认真实离地后再受支撑才播放。07出生／编辑退出Land=0，真实落地后Land=1。没有改运动、重力、风公式或已认可方案。
- 开发驱动查询API弃用、退出报告落盘和输入设备列表恢复；仅显式开发开关启用。不会默认控制用户操作。
- 用户收缩UI范围之前，设置文字区域已由200×33.34扩为420×60。正式Prefab编辑／绑定回读完成，生成入口因Framework模式拒绝；未切换模式或改生成区。07未继续做UI排版验收，不把该项写为已签收。

## 07包已验证的有限范围

独立根`Library/WindwardS8/20261026-delta07`，虚拟键盘与公开业务接口驱动，实际物理运动，无传送或危险关闭。

[九项断言](../../implementation/evidence/s8-delta07-assertions-20261026.json)全部通过；[首尾状态及声音](../../implementation/evidence/s8-delta07-bounded-observations-20261026.json)与完整轨迹一并保留。

1. 正式新游戏进入序章，Player实际内置7场景。
2. 出生稳定、贴纸编辑打开／退出没有误播落地；普通跳跃、空中重按、自然落地、短距离移动／刹停，死亡0。
3. 实际Jump／Land／Run音源volume=0.5；起跳1、落地1、脚步1，源BGM0.3沿用。自动播放观察不等于听感签收。
4. 地面与空中两次挥旗，Generated=2、FlagSound=2；暂停时坐标／游戏时间／挑战计时／发射数不变，恢复后继续。
5. 风场过期后fields=0、streaks=0、dustLive=0，额外fieldAudio=0；Q08继续静音。
6. 正式保存返回主菜单，隔离根产生3个progress文件，效果对象清理；正常退出码0。[保存文件摘要](../../implementation/evidence/s8-delta07-save-files-20261026.json)。未执行重启续玩或保存失败注入。
7. 观察期间runtime-messages.jsonl未产生，即该观察器注册后的托管warning/error/assert/exception无记录；不涵盖原生启动日志或全程性能保证。

06包的三档显示／菜单／设置结果保留为[历史有限观察](../../implementation/evidence/s8-delta06-bounded-observations-20261026.json)，不扩写成07包UI通过，也不再重跑。未跑森林／山顶业务、墙滑／墙跳新灰尘全部变体、死亡复生全链、两轮历史、关闭窗口保存失败／重试／取消、性能长测或完整A01—A19；旧S4—S7签收按原范围沿用。

## 编译与保护

修复批次主动MCP请求编译，第9次30秒间隔重连恢复后确认新MVID加载，非编译／非导入，再读取Console。Assembly-CSharp faba8fdb-c424-41fd-8f7d-1002434cb8e4；Game.WindwardPlayer.Runtime a5edf6db-6460-471a-afbd-36cf15d2ebde。受保护Game.Player.Runtime仍06612bc5-5670-4839-8956-11d3f98c2a41。

最终Edit／FrameworkScene未脏，非编译／非导入，background=false，1个键盘；独立测试包已正常退出。[现场](../../implementation/evidence/s8-delta07-editor-20261026.json)。最终Console为0错误、2条URP构建提示，[记录](../../implementation/evidence/s8-delta07-console-20261026.json)；重载中6条包内空Editor asmdef及连接日志的实际出现已保留，不以最终状态抹除历史。

[82项保护](../../implementation/evidence/s8-delta-protected-20261026.json)一致；[山顶57／森林79旧存档](../../implementation/evidence/s8-delta-prior-saves-protected-20261026.json)一致。Unity6000.5.4f1、Ember0.22.0、platformer-2d0.11.3及模板hash638e948a428eaa1d1f256e67d414776a沿用。旧Mountain、框架／PackageCache只读；无Git提交、推送、升级、部署或发布。

当前无需再安排UI功能或排版验收。新声音与灰尘／风粒子若需主观签收，可待用户短体验时确认，自动播放观察不能代替听感；不重新打开已签收手感。完整或长时间验收须另行说明范围并取得授权，不自动继续。


## 已实施资源与来源核对

正式三关每关装配1名玩家及1个MovementPresentation，静态场景回读Missing Script=0。新增表现仅读Player公开上下文，保留当前惯性、长短跳、墙滑／墙跳、挥旗准备／自动回弹、地面旗跳及死亡复生节奏。移动声音为Jump、Land及Run01/02/03/04/08，原音源0.5；8组灰尘序列及风粒子独立Sprite不增加物理组件／声音，不改风公式。风粒子以旧WindCreate频率、强弱速度／缩放为来源，最终使用原正式Prefab Controller的temp-wind2帧序。

A18静态映射覆盖28个方案槽、11张切片图、拿放各9帧，正式运行引用10张图。grab.png只来自旧Controller无入边的to air状态，旧自有脚本无调用；不据此增加动作。死亡／复生空Sprite为已签收隐藏阶段。未宣称所有动作表现已在07包预览通过。

复用现有钉钉进步体及NotoSerifSC源TTF，抽样中文／数字／标点／方向符号有源字形。动态TMP缓存HasCharacter(false)缺失不能推定源字体缺字；没有复制旧128MiB SDF。历史依赖清点2129项、44项TMP示例依赖及54处静态未解析引用只是当时审计结果，不作为当前运行资源缺失结论。

TMP Examples & Extras/Resources通过AssetDatabase.MoveAsset移为ArchivedResources，保留64个文件和GUID。后续已审计构建的示例非脚本资源为0，仍含34个示例脚本类型，不将其写成A14纯度全过；07包未另行扩大冗余清理。主菜单TitleText改为“风径”，4项原绑定及生成代码沿用。正式EUI、存档链、13项贴纸定义／11个拾取点保留。

## 历史失败与构建沿革

| 包／批次 | 真实结果与证据边界 |
| --- | --- |
| 01 | 新增表现前非开发包，144.07秒、185.97MiB，0构建错误／1字体警告；不是最新包 |
| 02 | 开发包，104.08秒、250.94MiB，0／0；只有主菜单启动观察，未进入玩法。首分离启动无可确认记录、首截图在EUI未就绪时黑屏均保留；后续稳定图有效。Computer Use审批超时期间约30分钟为空闲菜单，1813次采样不作为性能或长跑验收，退出0 |
| 03 | 准备包，109.13秒、250.94MiB，0／0；增量只确认主菜单标题／1280×720，未进入玩法。核对路径后终止自身空闲测试进程，退出-1只作清理。原“已含三关”结论撤回 |
| 04 | 构建成功、0错误／8查询API弃用警告；正式新游戏找不到序章，计划失败，没有执行跳跃断言 |
| 05 | 专用Profile构建失败Active build profile is null，无可运行包。动态lambda回调无法注册持久化事件，创建了不完整Profile；失败asset/meta以txt保留。后来公开CreateBuildProfile(callback:null)产生有效配置 |
| 06 | 显式7场景，0／0；首次真正进入序章，复现空中重按重复Jump与编辑结束误播Land。挥旗／暂停／清理及三档显示属于此包有限证据；保存返回和菜单退出0，不等于完整关闭事务 |
| 07 | 当前产物，0／0；修复后的核心增量九项断言通过，范围见上文 |

首移动表现代码误引用上层Assembly-CSharp的Flow／Stickers类型导致编译失败，改为只消费公开Player状态和InteractionLock后通过。风粒子错误候选temp-wind1无Sprite被装配审计拒绝；GetInstanceID在当前Unity版本编译失败后改为独立Guid种子。动态CodeDOM局部重名和访问非公开FontEngine方法也曾失败，改用公开TryGetGlyphIndex取得字形证据。这些失败不删除、不计作通过，不把工具执行失败混同产品运行失败。

初次自动驱动编译第5次30秒重连恢复；声音修复批次第9次恢复并确认新MVID后才继续。未用Editor.log、BatchMode或dotnet代替Unity编译，未重复提交结果未明的构建／编译请求。框架空Editor asmdef、首构建不可变字体警告和场景覆盖的未解决通用契约保留在两份框架交接中。

## 开发包隔离与证据使用

在项目根运行 `& .\Tools\Start-WindwardS8Prepared.ps1`，创建Library/WindwardS8独立子目录，停在正常主菜单，不执行自动输入。`-StorageRoot`可指定该目录树中的独立绝对路径；只在明确需要续玩同一测试根时复用。直接启动exe使用产品默认存储，不用默认存储做清档／失败注入。

开发诊断须显式传`-windward-s8-root <绝对路径>`才启用，调用PlayerData公开pre-init配置；runtime-current/history/messages及Player.log写入隔离根，capture.request让Player自身截图。自动驱动还须`-windward-s8-driver`，仅开发包／编辑器编译，使用公开InputSystem虚拟键盘与业务接口，不冒充物理键盘签收；命令接受前改为带ID文件，已接受／完成命令不得盲目重复。原计划、完整轨迹、截图、实际AudioSource观察与失败都保留。

## 如后续扩大验收范围时的证据矩阵

下表仅保留主需求与既有证据的对应关系，供后续明确扩大授权时使用。用户已停止本轮UI及完整验收；表中的缺口不是本轮待执行清单，也不要求重新跑旧路线。S7证据仍是分段物理路径、正式转场和自然结尾事务的组合，不是同槽全收集、无准备长跑；Lonely右侧开口探查不算已通过出口。


| 用例 | 可沿用的证据范围 | S8运行包仍需记录 |
| --- | --- | --- |
| A01—A03 | 已签收普通长短跳、墙滑／墙跳、挥旗准备／回弹／地面旗跳；S1/S2及S7物理路线 | 实际键盘反馈、动作／输入释放、中断及代表路线 |
| A04 | S2风16格、来源替换及销毁专项 | 实际运行包强弱／替换／清理；不能仅据编辑器判全过 |
| A05—A07 | S3承载／弹射／塌陷及S7实际机关路线 | 构建中运动、碰撞和表现一致性，受影响组合 |
| A08 | S4死亡／复生与S7全部40检查点恢复后继续输入 | 构建死亡事务、继续输入及已取内容保留 |
| A09 | S5键盘编辑人工签收，安全区停表／局部锁／保存专项 | 实际运行包开关、取消／放置、世界继续及恢复 |
| A10 | S7分段物理路线、正式转场、自然结尾事务 | 三关构建可加载、菜单／结尾／重开与引用释放 |
| A11—A12 | S6保存失败／取消／重试人工签收、历史及冻结事务 | Windows关闭、实际进程退出、重启续玩；两轮历史与统计 |
| A13 | 已签收键盘输入与页面范围 | 分辨率、键盘／音量／暂停；手柄暂缓且未通过 |
| A14 | 正式装配与来源表、资源映射 | 构建场景、实际打包结果、缺失对象与冗余资源 |
| A15—A16 | S4/S6计时、R、独立重开／队列专项 | Windows各阶段计时、退出重启和失败边界 |
| A17 | 13定义、11点物理拾取与保存证据，S7已闭合 | 构建内容表与拾取／放置／续玩；不无差别再走11条旧路线 |
| A18 | S1基础／S2地空挥旗／S4死亡复生／S5拿放已实现与签收的子集 | 11图帧映射完整性、左右／暂停恢复／中断及实际构建显示 |
| A19 | S2挥旗一次事件与风场静音、S4/S5既有声音签收 | 构建中的地空挥旗、替换／弱化／死亡换关及无加载噪声；Q08静音保留 |

完整验收前另行说明范围、必要性与耗时，按正式验证规范取得授权。自动结果不代替用户主观表现／听感签收。


## 历史准备证据索引

以下链接从三份合并删除的过程说明迁入，保留各证据原有时间和范围；新的通过结论以07包记录为准。

- [A18真实帧映射](../../implementation/evidence/s8-a18-frame-map-20261026.json)
- [摘要](../../implementation/evidence/s8-a18-static-summary-20261026.json)
- [报告](../../implementation/evidence/s8-build-01-report-20261026.json)
- [实际报告](../../implementation/evidence/s8-build-02-report-20261026.json)
- [二进制SHA256](../../implementation/evidence/s8-build-03-binaries-20261026.json)
- [构建报告](../../implementation/evidence/s8-build-03-report-20261026.json)
- [依赖审计](../../implementation/evidence/s8-build-dependency-audit-20261026.json)
- [稳定截图](../../implementation/evidence/s8-build02-main-stable-1280x720-20261026.png)
- [结果](../../implementation/evidence/s8-build02-startup-result-20261026.json)
- [完整采样](../../implementation/evidence/s8-build02-startup-runtime-history-20261026.jsonl)
- [编译证据](../../implementation/evidence/s8-delta-driver-compile-20261026.json)
- [状态](../../implementation/evidence/s8-delta03-main-20261026.json)
- [截图](../../implementation/evidence/s8-delta03-main-20261026.png)
- [报告](../../implementation/evidence/s8-delta04-build-20261026.json)
- [失败原文](../../implementation/evidence/s8-delta04-entry-failed-20261026.json)
- [编译](../../implementation/evidence/s8-field-compile-20261026.json)
- [装配报告](../../implementation/evidence/s8-field-wiring-20261026.json)
- [证据](../../implementation/evidence/s8-final-compile-and-main-binding-20261026.json)
- [Console](../../implementation/evidence/s8-final-console-20261026.json)
- [现场](../../implementation/evidence/s8-final-editor-20261026.json)
- [旧存档](../../implementation/evidence/s8-final-prior-saves-protected-20261026.json)
- [82项保护](../../implementation/evidence/s8-final-protected-20261026.json)
- [正式场景回读](../../implementation/evidence/s8-formal-scene-audit-20261026.json)
- [本批加载证据](../../implementation/evidence/s8-movement-compile-20261026.json)
- [清单](../../implementation/evidence/s8-movement-source-map-20261026.json)
- [报告](../../implementation/evidence/s8-movement-wiring-20261026.json)
- [观察入口编译](../../implementation/evidence/s8-observer-compile-20261026.json)
- [映射](../../implementation/evidence/s8-presentation-source-map-20261026.json)
- [资源清点](../../implementation/evidence/s8-resource-inventory-20261026.json)
- [源字体字形检查](../../implementation/evidence/s8-source-font-glyphs-20261026.json)
- [开始Git差异](../../implementation/evidence/s8-start-git-status-20261026.txt)
- [82项保护](../../implementation/evidence/s8-start-protected-20261026.json)
- [逐路径核对](../../implementation/evidence/s8-tmp-archive-retained-20261026.json)
- [配置](../../implementation/evidence/s8-windows-profile-20261026.json)

## 文档整理记录

2026-10-26按用户授权合并删除S8准备门槛、03号准备交付和自动增量工作日志三份过期过程说明；独有资源、失败、证据链接及后续验收矩阵已迁入本文件。删除前的完整工作区版本备份位于`.utmp/ember-doc-maintenance/before/S8-consolidation-20261026/docs/implementation/`。未删除evidence、构建、旧存档或S4—S7历史签收；两份仍有公开契约待办的框架交接继续保留。

本次只改项目文档，未触发Unity编译或重跑运行用例。文档审计前后均有3处与本轮无关的既有坏链接：技能integration.md的ProjectActions目标、活动模板glossary及封存模板glossary的包目录目标；未扩张到技能／模板封存修订。本轮S8文档及迁移的证据链接无新增坏链，历史git状态文本中的旧文件名作为当时记录保留。
