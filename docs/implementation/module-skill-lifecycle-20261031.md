# P3 真实模块关闭、Skill撤回与恢复

用户已决定性能优化后置，继续项目Skill与资产工作。本阶段完成真实模块关闭/恢复和第一批三个旧森林候选的只读审阅，没有进入Play或更改关卡运行规则。

## 真实关闭与恢复结果

Windward模块没有独立JSON开关；现行配置入口为源码EmberModule特性的Enabled参数。windward.level-authoring范围要求WindwardFlowModule与PlayerModule均启用。本轮仅将WindwardFlowModule的Enabled=true临时改为false，Player、authoring/trial扩展组合保持原样，没有反射注销scope或伪造guard。

阶段前18,568份相关文件逐字节备份并SHA核对，包含Skill维护源与发现副本、Windward源码、旧/新候选场景/meta、历史隔离库、部署/扩展/包记录，目录`.utmp/module-skill-lifecycle-20261031/before/`。原模块文件恢复前检查没有其他插入修改，再写回原始字节，不能用Git旧版覆盖已有修改。

关闭与恢复均主动经Unity MCP请求编译，确认完成事件标记、域重载后实际特性与程序集、非编译非更新和无编译失败后读取Console。关闭态Runtime MVID为abf58cd7-6d5d-4aaf-a733-a3d05ab530e7、Editor为2f8c54d1-3245-4fa5-8c31-73b8ce8ea123；恢复态Runtime为2e61de39-7d9a-4184-ae48-f0e0435e9580、Editor为cac1a35b-9db6-4345-8b87-d715caabe7b6。恢复源码字节相同，确定性编译MVID恢复原值是预期现象，另有本轮新的完成事件与实际Enabled=true证明，不用旧记录冒充本轮编译。

| 检查 | 实际结果 |
|---|---|
| 关闭后模块状态 | WindwardFlow=false，Player=true |
| 发现撤回 | 框架EmberExtensionDiscovery在域重载后自动撤回windward-create-room，官方预览已无待同步变化；维护源保留 |
| 关闭态guard | 返回“此技能没有有效的模板或项目所有权记录。” |
| 5个写入口 | RequireExecution、CreatePlan、GenerateContent、CreateDefaultTrials、WriteReceipt均以相同guard原因拒绝 |
| 写入前拒绝 | CreatePlan使用空参数负向探针，guard在参数校验前拒绝，测试目录未创建；未真正创建房间 |
| 恢复态官方预览 | 只计划安装windward-create-room，四个模板level Skill一致，无Errors |
| 正式恢复同步 | 审阅后调用SyncCurrentTemplateSkills；发现副本与维护源正文一致，guard=null，RequireExecution成功 |
| 同步后预览 | HasChanges=false、Errors为空，业务部署仍0.13.0，技能源0.13.1 |
| 受影响候选预检 | 森林新候选8份Single/Adjacent×Ready/Spent预设均无诊断，仅编辑期预检，不是新增输入或通行验收 |

关闭态撤回由包内`Core/Editor/EmberExtensionDiscovery.cs`的正式自动收回事务执行；本轮预览时已完成，所以没有人工重复同步或声称先取得一个不存在的待撤回预览。恢复态则明确审阅新安装预览后执行官方同步。没有手写`.agents`发现文件或安装hash。同步调用一次返回不完整结果，恢复后先读取已写restored-checks.json和官方状态确认成功，没有重复提交该事务。

最终Console为0错误、2条MCP WebSocket断连警告，保留未清除。关闭/恢复编译确认时均无脚本错误，不能把连接警告算作零警告。中间首次证据写入因备份进程尚未建立docs目录而被拒绝，目录建立后补写成功；当时未发生模块/业务写入。全部实际证据见[本轮目录](evidence/module-skill-lifecycle-20261031/plan.md)，尤其compile-off/restored、off-checks、restore-preview、restored-checks、restored-forest-preflight和final-editor-state。

## 首批三个旧森林候选审阅

仅通过已加载资产API只读核对ConnectionClosure20261031/Forest中的FirstStep、BrokenRoad、StandOnMantis；没有调用迁移、保存或运行，原记录见[只读清单](evidence/module-skill-lifecycle-20261031/legacy-forest-first3-review.json)。

| 候选 | 旧能力文本 | 真实Profile | 旧预设 | 已登记检查点 |
|---|---|---|---|---:|
| 森林入口 · First Step | 空数组 | 未绑定 | 6份，全部LegacyDiagnostic | 2 |
| 断路 · Broken Road | 空数组 | 未绑定 | 6份，全部LegacyDiagnostic | 2 |
| 螳螂承载 · Stand on Mantis | 空数组 | 未绑定 | 6份，全部LegacyDiagnostic | 1 |

三关均有默认出生，旧图18个房间均未绑定Profile。源码中LegacyDiagnostic明确返回null routes，独立挥旗仍由旧waveUnlocked/waveUses初态控制；它们不是新精确白名单玩法的验收预设。空旧文本既不等于“允许无能力”，也不等于“全部允许”，不能自动转换。`Locked`保留为历史/负向诊断，不能当作新正式关卡制作初态。

Profile模式会捕获图中的能力路线，不能只改其中三个房间/预设的模式而留下其余15个房间没有Profile。下一阶段应先为该18房间图形成明确的能力/解锁分区计划，再在新迁移预设中分批实施，保留现有旧诊断预设和身份。逐关审阅实际机关与能力用途；出现集合差异时依既定解锁关、明确事件对象和端口阶段设计，不能靠旧文本猜测或静默全解锁。正式路线采用仍需另行授权。本轮没有改变任何旧关运行规则。

## 收束与下一阶段

最终WindwardFlow与Player均启用，无Play/试玩/清理、无编译/更新/编译失败，原B02Candidate干净。18,568份保护项无缺失、模块源码及Skill正文/全部候选和隔离存档字节未变；官方安装记录中5个Skill的installedAtUtc由同步更新，没有ID增删或正文变化。追加接续文档后保护清单还会包含该预期文档改动，见protection-final.json。

性能优化按用户新优先级后置，既有Profiler和低帧问题保留，未修复或重新验收。下一步为旧森林图制作能力/解锁分区迁移计划，继续对照18房间逐批审阅；同时保留新森林候选人工玩法、美术、评级及自动控测稳定性待验。当前未执行长试玩、全量测试、正式存档迁移、路线采用、业务Apply、包升级、构建、提交发布。

本轮模块已恢复，无持久功能源码差异；如需撤回文档，仅逐项审阅追加内容。发现副本或安装记录需要恢复时用当前身份的官方预览/同步，不直接覆盖旧安装记录，不删除本轮备份、存档、旧GUID或历史证据。
