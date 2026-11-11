# S5 第一个正式拾取与检查点续玩

> 2026-10-24 最新结果：首平台移动跳跃、贴纸漂浮/拾取及旗面编辑已获用户人工签收，现场已释放。见 [S5 签收与剩余门槛](../archive/stages/S5-manual-signoff-and-remaining-gates-20261024.md)。下文未签收/未修复与旧版本均属历史记录；只读结尾旗面视图仍待完成，手柄暂缓，不将 S5 全阶段无条件标为完成。

> 2026-10-24 当前接续：[S5 旗面表现与森林十点装配](S5-presentation-and-forest-20261024.md)。本文件保留当时范围及证据；本批新增表现与十点装配已通过增量验证，S5 人工签收及原世界拾取特效仍待完成。

> 2026-10-23 后续进展：见 [S5 背包／旗面事务与安全区编辑](S5-flag-editor-20261023.md)。本页历史证据及范围保留。
状态：**一个正式贴纸拾取→背包提交→单槽保存→独立新 Play 检查点续玩最小闭环已完成。** 首轮报告前11项通过但整体FAILED，合法检查点断言修正后以原存档定向续玩10项通过；未重跑前11项。S4已签收基线保持，S5其余内容未完成。

## 实际接线与保护

Unity 6000.5.4f1，Ember 0.21.4（7386190aade0），platformer-2d 0.11.1/hash `22dd884949be5e2697a2606d5da00c46`。未升级、部署、提交、推送或发布；旧 Mountain、框架和 PackageCache 只读。

- `WindwardStickerCatalog` 正式身份目录：13 个定义 ID 和 11 个 pickupId→typeId→源 scene/PrefabInstance/世界坐标映射，由既有迁移目录生成。此处是身份数据，完整图标／旗面尺寸与 UI 定义绑定仍待 S5 后续。
- 现有 `Assets/Game/Levels/Windward/prologue.unity` 只增补 `prologue-sticker-13`，原坐标 (131,6.75)、2×2 trigger。没有创建新关卡或候选，没有移动检查点、地形、机关。[场景块对比](evidence/s5-prologue-assembly-20261023.json)：原 406 条对象无删除，只有 SceneRoots 追加引用，新增 5 条拾取相关对象。
- `WindwardStickerPickup` 在正式会话与产品数据就绪后显示。真实 OnTriggerStay2D 只接受当前关卡活动玩家；通过 S4 `ReadProgressSnapshot` / `TryCommitProgress` 一次提交 collectedPickupIds 与 bag，实例 ID 为 `pickup:prologue-sticker-13`，typeId=13。
- 提交后立即隐藏碰撞与视觉、阻止重复发放；单独调用 S4 `SaveAsync` 写槽 0。失败保留内存成果与错误，`SaveCommittedAsync` 只重试落盘，不重新授予。续玩等保存进度应用后再决定显示，已收集物保持隐藏。
- 当前世界标识使用原 `icon-game.png` 的静态 Sprite（32×32、PPU16、Point），不宣称旧 Sticker-idle 动画、拾取特效或听感已还原。完整表现及人工确认留后续。
- 未修改 PlayerFeel、重力、风公式、玩家方案和 S4 生命周期业务；[82 项保护核验](evidence/s5-pickup-protected-20261023.json)一致。

验证继续复用现有 S4 Boot 和隔离存储服务，仅增加 S5 分支。`LaunchStickerPickup()` 运行新增首轮；`LaunchStickerResume(report)` 只消费已有隔离存档，不重做拾取。后者允许首轮 FAILED 报告，但必须含已通过的“single-slot read contains exactly one correct item after retry”检查，且报告／存储路径都受既有项目范围限制；不把该 FAILED 报告改写为 PASSED。

## 编译与资产准备失败

首次编译缺少 Game.Module 引用，CS0103，已修正。保留[编译失败](evidence/s5-pickup-compile-first-failure-20261023.txt)。修正后主动编译完成于22:23:06.7937324，错误0，新程序集 MVID `c5436581-1dc7-4d98-a3b0-753cdd139181`，Console0错误/警告；第2次重连恢复。

首次目录 authoring 使用 EditorJsonUtility 读取普通扁平 JSON，字段未填入，Validate 在 CreateAsset 前拒绝。改用 UnityEngine.JsonUtility 读取相同数据后 13/11 校验成功，没有保存错误目录。资源刷新曾返回一条不含具体资产的 immutable packages 警告，随后的 Console 查询已无该警告；本任务未写框架或 PackageCache，不根据该文本臆断修改来源。[实施与资源摘要](evidence/s5-pickup-implementation-20261023.json)保留这些事实。

## 首轮真实接触与保存证据

[s5-pickup-20261023-222830-88d752](evidence/s5-pickup-20261023-222830-88d752.json) 整体 FAILED，前11项通过、errors=[]：正式序章进入、初始空背包／旗面、原位置与触发器、13/11目录、非玩家拒绝、真实接触后原子提交、主动 drain 保存失败时保留内存、重复接触去重／隐藏、恢复保存服务、失败不覆盖旧盘、重试写入后盘中恰好一份正确贴纸。

测试只安排玩家到正式拾取点造成物理接触，并返回入口附近；没有移动拾取物、关闭危险物或修改路线。不把它称作 S7 原路线可达性通过。

失败断言误要求保存检查点始终等于开始时记录的入口基线。原存档索引槽0实际指向 `prologue/690271518/6271823670815076622/checkpoint-9025530827235013759`，原配置位置(-17,-5.5)，并非拾取点。返回入口区域可正常激活这个原检查点，旧断言忽略了合法的检查点变化。只修正验证：首轮比较当前合法基线，定向新 Play 再核对已存记录与原场景检查点、实际提交位置、落地与控制。业务和关卡不为满足断言而修改。

首轮报告、原始存档引用及 `.utmp/s5-pickup-first-store` 续玩前备份保留。未重跑已通过前11项；只从其已验证落盘的记录执行定向续玩。

断言修正后主动编译完成于22:35:00.2950202，错误0，MVID `2e584ec7-c908-475a-b562-343e01c3d3db`；第3次重连恢复，Console当时只有2条MCP WebSocket重载断连警告。新Play启动前已确认新入口加载。

## 边界与下一步

本轮不重跑 S3、S4 通过用例，不调用 Prepare/Create/ResumeUnwired。只安装序章这一个正式拾取点；森林10点未装配，山顶保持0点，0/3不投放、不赠送、2不补造。旗面事务／正式EUI／局部交互锁与对应动作仍待 S5，手柄暂缓；全路线及11点可达性属于S7，完整构建验收属于S8。

代码和资源修改后的编译、刷新与断连均遵守框架正式 MCP 规则。重连查询原任务，不重放已提交的运行；未用 Editor.log、BatchMode 或 dotnet 替代验证。


## 定向续玩最终结果

[s5-pickup-20261023-224042-4121c7](evidence/s5-pickup-20261023-224042-4121c7.json) **PASSED，10项，errors=[]**。无内存会话的新 Play 读取上一轮同一隔离存储；保持 RunId、唯一正式拾取 ID、实例 ID/typeId，提交位置(-17,-5.5)与源检查点完全一致；真实落地、生命／控制正常；已收集对象保持隐藏且 Commits=0；重复请求不发物品、不新增保存；再次保存回菜单成功。

因此前轮失败的检查点假设已由新 Play 的正式读盘、源检查点匹配和实际恢复证据解决。此前11项不重跑，首轮整体FAILED不改标。首次Play第3次重连恢复，定向新Play也在第3次恢复；没有重放启动。运行自动结束后实时 MCP 确认 Play=false、FrameworkScene，现场未作为人工验收入口交付。

下一步为S5背包／旗面原子放置事务与正式EUI、局部编辑锁；可按计划再装配森林10点，但原路线可达性仍属S7。本轮没有用户人工表现签收，也未覆盖完整拾取动画／音效、旗面UI或手柄，不以本业务闭环代替它们。

最终 Console 0 错误／0 警告；82项保护再次核对一致。此后仅写文档与证据，没有再改脚本或资产。
