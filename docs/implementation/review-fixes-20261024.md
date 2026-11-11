# 2026-10-24 审查问题增量处理

> 2026-10-24 最新结果：首平台移动跳跃、贴纸漂浮/拾取及旗面编辑已获用户人工签收，现场已释放。见 [S5 签收与剩余门槛](../archive/stages/S5-manual-signoff-and-remaining-gates-20261024.md)。下文未签收/未修复与旧版本均属历史记录；只读结尾旗面视图仍待完成，手柄暂缓，不将 S5 全阶段无条件标为完成。

## 基线与范围

Git 基线 `4246e53`。用户此前的 8 笔提交已经存在，本轮不重复提交、不推送。
接续时已安装 Ember **0.21.5**，已部署 platformer-2d **0.11.2**，模板封存 hash `986ceff5bf74695b8c82a33347a48d7d`，Unity **6000.5.4f1**。
部署记录中的 `frameworkVersion: 0.21.0` 是模板元数据，不能当作当前解析包版本。
包、模板、AGENTS/CLAUDE、技能登记及支撑相关文件在本轮开始前已由框架更新；不覆盖这些用户已有改动，不重复部署。

Windward MCP 实例为 `Windward@14c64878d656e2e5`。开始时该实例尚未出现；重新出现后明确选中，确认处于 Edit、FrameworkScene，非编译状态。本轮未操作框架编辑器、旧 Mountain、PackageCache 或模板封存原稿。

## 已修改

1. TMP 调试示例的 `using UnityEditor` 加上 `UNITY_EDITOR` 条件。保留 MonoBehaviour 及原 GUID；这是编译边界修复，不代表已经完成 Player 构建。
2. `WindwardS5FlagAcceptance` 两处选择前等待 `ContentReady`，涵盖首次打开和重新打开，避免 `PageReady` 后展开动画尚未结束就选择。
3. 旧 `LifePresentation` 验收不再解引用恒为 null 的兼容 `Presentation` 属性，改读公开 `DeathCurtain.State` 的 Covering / Covered / Revealing。生产死亡节奏、镜头冲量、计时与遮幕参数未改。
4. TMP 示例手机号校验改为越界 OR；两处 VertexShake 事件比较改为相等比较；两处 FPS 颜色先判断 `<10` 再判断 `<30`；VertexJitter 按文本字符数初始化并在增长时扩容，保留已有字符动画数据。
5. TMP 旧 UI DLL 的 259 次脚本引用，精确转换为当前 UGUI 对应 MonoScript 的 GUID 与 `fileID: 11500000`，涉及 19 个示例文件。通过旧 managed type ID 对当前 namespace/type 的 MD4 值匹配，17 种类型均有唯一对应，不按字段相似度猜测。详见[完整映射](evidence/review-tmp-ui-remap-20261024.json)。未改对象 ID、层级、生产 EUI 或导入整个示例包。
6. 实施索引首屏改为当前 S5、真实版本和支撑缺陷入口；S3 旧“未签收”摘要明确归入历史快照，原记录保留。

## 支撑修复的消费核对

本轮没有再次修改 Player 支撑实现。框架更新已部署 `EntityGroundContact2D`、传感器真实接触采样、接触法向相对速度与一次起跳消费锁等配套实现。
实际 `PlayerController` 初始化和每物理步均调用 `Observe(Context.Support.ResolveContact(_sensors.GroundContact), ...)`。
旧 `Observe(bool, float, float)` 兼容入口仍保留严格判断，是新契约明确的兼容边界；不能据此判定修复未部署。

历史失败和无效探针保持原样，见[原支撑缺陷交接](S5-ground-support-framework-handoff-20261024.md)。本项目原平台增量验证和用户人工复验完成前，不能宣布缺陷与 S5 人工验收全部关闭。

## 编译与增量验证

本批代码完成后主动调用 `refresh_unity(scope=all, mode=force, compile=request)`，观察到 compiling，域重载断连后按框架规则间隔 30 秒恢复查询，第 2 次恢复。
新 Assembly-CSharp MVID 从 `452785f9-b59e-4ac9-9b00-3845f01255c6` 变为 `bcd5211e-a835-4471-bf7f-989ef9dfc407`，`ReviewDelta` 方法已加载，编译/域重载已结束；随后 Console 错误/警告为 0。见[编译证据](evidence/review-compilation-20261024.json)。

新增 `LaunchReviewDelta` 仅复用已有 Boot、正式序章和隔离存档，范围为：

- 原首个平台目标 120 / 30 FPS 下实际键盘移动、支撑机会和起跳消费；目标帧率不能表述为实测稳定帧率。
- 旗面首次与再次打开：PageReady 阶段拒绝选择，ContentReady 后允许选择，正常收起动画释放。
- 一次死亡过程的公开 Covering / Covered / Revealing 状态，验证替换后的断言。

本轮已请求启动一次，预期报告路径 `evidence/review-delta-20261024-031715-76099f.json`。首次报告已生成，结果 FAILED：验证驱动请求不存在的 `Move` 动作，实际配置为 `Direction`。失败位于准备阶段，只有正式序章启动检查通过，未执行支撑、旗面或遮幕断言。已仅修正驱动动作名，保留首败报告；本次修正尚待主动编译和复测。MCP 服务断连恢复后先核对 Play/Console，再请求本批编译，不能引用上一批 MVID 作为修正后的编译证据。

82 项保护哈希全部一致，见[保护核验](evidence/review-protected-20261024.json)。未重跑旧 S3 路线或未受影响的 S4/S5 业务链；未执行 Windows 构建或全量测试。

## 未闭合项及边界

- TMP 剩余 **54 次**无法静态解析的引用，见[逐项位置](evidence/review-tmp-unresolved-20261024.json)。当前扫描范围为示例目录全部文本文件、当前 Assets 与 PackageCache meta；原审查给出 314 次，本轮初始序列化资产扫描为 313 次，不能将不同扫描结果硬凑为同一基数。259 次修复后当前扫描为 54 次。
  剩余包括旧基础材质/纹理、LightingSettings、HDRP 脚本/材质/Volume 等；当前官方示例 unitypackage 也未包含对应 GUID 资源。本轮没有为示例安装 HDRP、任意替换材质或删除历史示例。这部分仍需上游完整依赖或单独确定示例保留/迁移范围。
- `.agents/skills/ember-platformer-add-state/references/integration.md` 的 ProjectActions 链接仍需框架技能源修复后封存与正式同步。已读正式 API：消费端 `PreviewCurrentTemplateSkills` 从包内封存源取内容，`SyncCurrentTemplateSkills` 复核源、身份、hash 与差异；不能以修改项目副本冒充包内源，或直接改安装副本/登记哈希绕过。建议上游使用明确的项目根相对路径 `Assets/Game/Documentation/platformer-2d/ProjectActions.md`，避免源目录相对 Markdown 链接在发现目录失效。
- 文档严格审计发现上述技能链接及新模板 glossary 链接在部署目录和封存原稿各一处失效，前后相同，本轮索引未新增坏链接。封存原稿保持只读；上游应将消费项目词典入口指向 AGENTS 的动态包路径规则，避免假定 `Packages/com.ember` 是物理目录。
- S5 人工验收仍未通过；S3/S4 已签收基线保留；手柄暂缓、S7 全路线、S8 构建仍未完成。

## 首轮历史停止点（已由下方接续结果更新）

专项启动后 MCP 断连，按正式规则每次间隔至少 30 秒重试，共 10 次全部失败；后续为 HTTP 8080 服务无法连接。已停止依赖 MCP 的操作，不重复启动测试、不使用 Editor.log、BatchMode 或 dotnet 替代验证。最终 Play 状态未能通过 MCP 确认。

首批代码有编译通过证据；最后 `Move` → `Direction` 驱动修正尚未主动编译验证。请确认 Windward MCP 状态并在 Unity 中手动触发编译；若仍有错误，提供首条编译错误及完整堆栈。恢复后先确认真实状态，再主动编译并确认新程序集，最后运行一次 `Game.WindwardFlow.Editor.WindwardS4Setup.LaunchReviewDelta()`。不运行 Create、Prepare 或 ResumeUnwired。

## MCP 恢复后的增量结果（2026-10-24）

当前 Direction 修正和后续驱动修正均已主动请求 Unity 编译，逐批确认新 MVID、编译/更新结束并读取 Console。Direction 编译证据见 [记录](evidence/review-direction-compile-20261024.json)；最后一批 MVID 为 `9a3a7a7c-514a-4b03-9297-127c486d148a`，见 [重开修正编译记录](evidence/review-reopen-compile-20261024.json)。该批编译错误为 0，曾有 MCP 连接警告；最终现场 Console 错误/警告均为 0。

失败与修复逐项保留：

| 报告 | 真实结果与处理 |
| --- | --- |
| [103924](evidence/review-delta-20261024-103924-bec8e1.json) | FAILED。驱动恢复输入设备筛选时使用了可变底层数组的只读视图，清理异常遮蔽主异常。改为独立数组快照，分别记录主失败与清理失败，并始终恢复自有临时设置。 |
| [105133](evidence/review-delta-20261024-105133-04d33c.json) | FAILED。Direction 输入已经为 1，但按编辑器实时等待取样时角色已走出首平台进入 wall-slide，不能据此判定支撑契约失败。驱动仅在移动探针内控制模拟步进，完成后恢复原 captureDeltaTime。 |
| [110340](evidence/review-delta-20261024-110340-4b013b.json) | 整体 FAILED，12 项检查已通过，失败为第二次旗面打开抢在物理支撑恢复前。原首平台两档移动、支撑与起跳断言已通过；不将整份报告称为通过。 |
| [111451](evidence/review-delta-20261024-111451-104002.json) | presentation-only 剩余专项 PASSED，15 项检查通过、errors 为空。首次与再次打开均验证展开前拒绝选择、ContentReady 后允许选择；验证正常收起、死亡 Covering/Covered/Revealing 与测试清理。 |

首平台通过证据包含：受控模拟 120 档移动速度 Y=`6.979704E-05`、30 档 Y=`0.000145435333`，两档均保留 Contact 支撑和 CanJump，并在单次按键后起跳、消费支撑。这里的 120/30 是通过 `Time.captureDeltaTime` 控制的模拟频率，不是实测稳定渲染 FPS，也不是低帧率全路线验收。原用户人工丢跳问题仍待人工复验，不能代签 S5。

重开修正仅让验收驱动等待冻结解除、真实支撑恢复、落地阶段结束和交互锁释放；没有放宽生产 TryOpen 条件或修改玩家节奏。`LaunchReviewDelta(true)` 跳过已通过的移动探针；首次打开作为重开检查的必要前置保留。未重建场景、候选或 EUI，未运行 Create/Prepare/ResumeUnwired，未重跑 S3 及未受影响的保存业务链。

最终 Play 后断连按正式规则第 4 次重连恢复；期间只出现 Unity Farm 时未操作该实例。重新选中 Windward 后确认 Edit / FrameworkScene、非编译/非更新、captureDeltaTime=0、targetFrameRate=120；见 [最终现场记录](evidence/review-delta-final-state-20261024.json)。[82 项保护核验](evidence/review-resume-protected-20261024.json)全部一致。首次失败和全部复测报告保留。

下一步是 S5 人工复验原首平台移动跳跃及既定贴纸/旗面表现。TMP 剩余 54 次示例依赖、技能源链接、S7 全路线及 S8 构建边界继续沿用上文；本次专项通过不替代这些未完成项。
