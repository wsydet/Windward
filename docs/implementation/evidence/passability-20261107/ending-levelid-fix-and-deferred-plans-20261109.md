# 山顶结局门禁修复、定向复测及剩余方案 · 2026-11-09

## 本轮结论

P05 已修复并完成原装 SummitChapter 实际出口→结局保存→离场→继续最新已完成槽位的闭环。P01–P04 仅核对原因、整理方案，没有修改设计 JSON、已确认布局、Room、Graph 或能力参数。33 房输入覆盖、66 个声明图方向的历史统计仍为覆盖统计，不表示全部通过；完整新游戏端到端、正式 Profile 资格仍未验收。

## 现场与编译

开始核对原 Play20 暂停在原装 Top (385.117,93.640)，健康100、速度0，同 Run `e0eb80d3608d45d69eb8e62eebe3c535`，126 死亡、11 收集，没有重复启动或导入旧档。

为使 C# 修复实际加载，先 SaveAsync→ReadAsync→RequestReturnAsync 正常离场，再通过原测试工具正常停止，显式请求 Unity MCP `refresh_unity(scope=scripts, compile=request)`。查询先观察到正在编译，之后编译/导入结束、域重载完成。产品程序集 MVID 从 `0dba591b-96c8-4ef3-b6cf-1e411fa063bb` 变为 `96167bae-3664-44c2-8a86-2d1e5bbd85e7`，新方法已反射可见，随后 Console 错误0。

仅为编译后的定向复测启动一次受控 Play21，继续直接使用刚保存的原隔离库 `Library/PlayerFormalAcceptance/86b7e2bad34a4f58a8ddde0e228d9abd`，未复制或导入历史归档。续玩前核对轮次、LevelId、126 死亡及11收集；正式 ContinueAsync 按存档检查点恢复至 Top (348,92.64)，不是按暂停坐标恢复。详见 `ending-fix-20261109-before-compile.json`、`ending-fix-20261109-returned.json`、`ending-fix-20261109-store-bound.json`、`ending-fix-20261109-latest-continued.json`。

一次开发设置 setter 因未启用 FSM Blueprint 扩展被拒绝，未修改设置或启用扩展；确认现有白盒开关本来就是 false 后，使用允许的正式 LevelTrial Play(true) 入口继续。未绕过扩展门禁。内存输入驱动两次 C# 表达式错误未执行任何续玩，修正后只提交一次实际续玩。

## 修复内容

仅修改 `Assets/Game/Module/WindwardFlow/WindwardEnding.cs`：抽取既有 RestoreEnding 的终点判断为 `IsEndingLevel`，供正常 CompleteRunAsync 与恢复入口共用。保留旧 `summit` 兼容；其余关卡必须经现有 ChapterRoute.Validate，并被其中 ending 连接的 source/localTestSources 明确接受。没有通配字符串放行，没有改关卡 ID、路由配置、出口位置或其他事务门禁。

加载后的定向门禁检查：

| 对象 | 结果 |
|---|---|
| 旧 summit | 接受 |
| 原 SummitChapter | 接受 |
| 原 SummitExitLocal | 接受 |
| 原 PrologueChapter / PrologueExitLocal | 拒绝 |
| 原 ForestChapter / ForestExitLocal | 拒绝 |
| null | 拒绝 |

证据：`ending-fix-20261109-compiled-gate-checks.json`。局部入口本轮做的是门禁检查；实际结局闭环使用原装整章，不将其冒充两套入口都完整实走。

## 实走与持久化结果

- r230：继续最新检查点后中立落稳。
- r231：使用真实 D/Space 沿原台阶到山顶脊线，健康100。
- r232：只持续 D 在原台阶侧面受阻，限时未触发出口；作为输入尝试失败保留，不判产品回归。
- r233：按原走法补正常跳跃跨台阶，实际抵达出口；等待 EndingCommitted=true、EndingBusy=false、EndingPageReady=true 后才结束输入。健康100，本轮新增死亡0。
- 结局正常写入完成记录；重复 CompleteRunAsync 被拒绝。LeaveEndingAsync 后继续当前已完成槽位，恢复结局页，Active=null、Finished，不生成玩家。SuccessfulSaves=2（检查点续玩写入及结局写入），恢复完成记录没有额外保存。
- 冻结完成轮次、lastCompleted.runId、completedRunId 与原 Run 一致，保留126死亡、11项收集和原有能力/event。并非从全新游戏连续通关证明。

证据：`forest-start-20/EndingFix-r230-latest-continue-settle.json`、`EndingFix-r231-original-stairs-to-crest.json`、`EndingFix-r232-physical-exit-and-commit.json`、`EndingFix-r233-native-step-exit-and-commit.json`，以及 `ending-fix-20261109-completed-continued.json`。

证据导出曾两次直接序列化整个 CheckpointProgress，因 Vector2.normalized 自引用失败，Console 保留两条 JsonSerializationException。这是测试导出器错误，结局写入与恢复已完成；改为仅导出标量、Project、checkpointId 后证据成功落盘。没有修改产品代码来迁就导出，也没有重新触发结局覆盖记录。不能报告最终 Console 零错误。

完成记录备证 `.utmp/passability-20261107/completed-ending-fix-21.bin` 为2260字节，SHA256 `07d6f267dd8d0752a80e11ba0a4d475c73d0a77cd4e8814361d31bfd9a7436ef`，已重新读文件核对；归档只备证，不恢复。

## 其余问题的原因核对与方案

以下“原因已证实”和“待区分走法/布局”分开记录。来源 BoxCollider 静态摘录见 `deferred-causes-20261109-serialized-boxes.json`；该摘录不含全部 Prefab 覆盖和 Tilemap，不能当完整物理可达性证明。序章C另外导出原生 Tilemap 单元与层级变换，见 `deferred-causes-20261109-prologue-c-tiles.json`。

### P01 FlyingMantis 右岸到 Top/3

已知：默认→载具→右岸及 Top/3↔LonelySticker 局部均已有通过证据，失败集中在两者之间的上层攀升，不能归咎连接未加载。原生上层实体包含 X=[158.5,170.5], Y=[94.5,95.5] 横板，以及右侧 Y=95.5–101.5 阶梯实体，直接从下方靠上不能穿过。r45 从载具左跳后向右挥旗，实际产生 vx=-15 的反冲；源码 WindwardFlagDefinition 在生成时使用 `-_direction * RecoilSpeed`，这是既有机制，不能把朝右挥旗当作朝右加速。现有失败不足以证明整条路线不可达。

方案 A（先执行的无布局诊断）：记录载具相位、落脚点、旗方向窗口、实际反冲及蹬墙转换时机；按反冲方向规划入侧与接墙，分段验证登上横板，再接 Top/3。只改变真实按键，不调能力/手感。

方案 B（仅在 A 无法形成可靠路线后提出设计变更）：保留房框和 Top/3，在右岸到上层横板的高度差间补单向踏点链。需先提供逐格坐标、碰撞/危险净空与预览供确认，再同步设计与 Unity；本轮未布置踏点，不给未经实测的坐标冒充定稿。

### P02 序章 C 长缺口

原生实体 Tilemap 的左侧台面 X=[67,71]、顶面 Y=-8.875；中柱 X=[81,85]、顶面 Y=-6.875，首段横向空隙10、向上2。该表来自带 TilemapCollider/CompositeCollider 的序列化单元，不是渲染缺失。原装 Legacy W、F 被锁定，禁止补发 F 来通过。r49 实际使用剩余0.04秒土狼窗口跳出，触墙后出现 VerticalBranch，随后向外位移并坠落；已经证明蹬墙发生，尚不能证明高度/距离在所有合法输入下都不足。

方案 A（推荐先做）：保留原 W、房框与地形，分别记录起跳边界、首次接墙高度、纵跳→横跳转换窗口与第二次接墙，验证墙顶水平净空及后半缺口。不能仅由一次失败判定需补平台。

方案 B（设计确认后）：在首段10单位缺口增设一处中继踏点，并单列后半缺口方案；需先以真实 W 轨迹确定踏点坐标和危险净空，提供预览，得到确认后才能改设计/实体。当前不改能力锁或原台面。

### P03 JumpMushroom Bottom/0 回落

原因已确认：生成缺口 X=[17.5,18.75] 正确，但原生两板碰撞 X=[17.5,18.5] 与 [18.5,19.5] 覆盖它。r4目标、保存和运行位置一致，整房只位移一次；不是重生成公式或加载顺序错误。详细证据沿用 `jump-bottom-cause-review-20261109-r102.md`。

方案 A：保留原实体与上行玩法，将该连接明确为单向上行，返回使用已有其他路线；需要确认改变双向接口约定及路线可接受性，不能仅把失败台账改成通过。

方案 B：保留双向要求及房框/端口，在现有原生阶梯中开出与名义缝一致的至少1.25单位净空，并维护右侧落脚板；会改变已确认地形/碰撞和视觉，必须先出局部前后预览并确认。不能仅关闭碰撞却保留看似可站的台阶。两方案本轮都未执行，也未增加下穿能力。

### P04 TravelWithMantis 左高台返回

本次失败直接原因可定位：r128 从 (177.853,152.390) 起跳，约 (181.99,155.93) 出现右墙接触、vx=0；序列化原实体 X=[182.5,183.5], Y=[156.5,157.5] 与上方 X=[181.5,184.5], Y=[157.5,158.5] 构成该处头顶/侧壁。随后慢落至 (200.96,140.75) 原危险区死亡。真实 FW/event 均具备，不是解锁拒绝；但这仅证明该走法撞墙，不能判定整条返回路线不可达。

方案 A（推荐先做）：沿已通过的原生螳螂/蘑菇路线分段反向验证，实测起跳时机、墙边外侧转换和下一处安全承接；保留实体与危险区。不把一次长距离慢落当作唯一返回方案。

方案 B（设计确认后）：若要求左高台稳定直接返回且现有路线无法复现，在该上壁外侧到右侧安全承接区间补单向下降踏点；需先提供坐标/净空预览，避开原螳螂与弹射轨迹。房框和两条 Crossroad 接口保持，不直接修改K方案A的整房摆放。

## 保护、当前交接

67个受保护文件（33场景、33Room、冻结 rooms.json）指纹全部与基线一致，见 `ending-fix-20261109-protection.json`。本轮产品改动仅结局 C#；没有改布局、设计JSON、Graph或新增发布。

最新现场为 Play21 暂停的已完成结局页：同轮次、EndingCommitted=true、EndingPageReady=true、EndingBusy=false、Active=null、Clock.Finished。IsTransitioning=true 是结局持有状态，不是卡在场景加载。不能继续把 r229 的 Top 玩家坐标当当前现场，也不要恢复 r229 归档覆盖本轮完成记录。

后续优先做 P01/P02/P04 的无布局输入诊断；需要采用上述任何设计/接口改动时，先展示具体预览和范围，再按用户选择实施及复测。FollowCloud 云下直接再登乘的辅助路径也仍保留待复核。
