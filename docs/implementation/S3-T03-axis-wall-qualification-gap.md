# S3 / T03 竖直弹射水平控制与墙跳资格交接

消费更新（2026-10-20）：现场已升级 Ember0.20.4/platformer-2d0.9.0，恢复清单核验完成。P02/P03 新公共策略已在独立项目请求接线中消费，30个唯一玩家用例最新结果通过；同时修复独立 Flag 输入未遵守弹射门槛的项目遗漏。见 [消费、失败修复与剩余门槛](S3-T03-0204-consumption.md)。下文保留旧版缺口复现和维护交接原稿；默认旧策略仍可复现原行为，是兼容性保留，不代表新策略失效。S3未整体签收。

2026-10-20。关联 [S3 接入方案 P02/P03](S3-moving-platform-integration-plan.md)。**两个玩家侧契约缺口均已在独立最小白盒复现；这不是 S3 接入或验收通过。** S2 仍待听感确认，手柄暂缓；当前认可手感保持不变。

## 环境与复现边界

- Unity `6000.5.4f1`，Ember `0.20.3`（`com.ember@53bd7552e43f`），platformer-2d `0.8.0`，部署内容 hash `003c4429f265bbcd8d377bf375c2c15c`。
- 版本读取自实际包与 `Assets/Editor/EmberDeployedTemplates.json`。部署记录中的 `frameworkVersion=0.20.0` 是记录值，不当作当前已安装包版本。
- 实际连接 `Windward@14c64878d656e2e5`，`Application.dataPath=C:/Users/wuyu/My/Windward/Assets`，正式 Skill 门禁返回 null。
- 当前认可方案 `Assets/GameResource/Resources/Config/WindwardPlayer/WindwardWaveTrajectoryCandidate.asset`。独立场景通过正式配置选择这个方案，运行冻结实例；没有修改方案、移动惯性、普通跳、旗跳或墙跳参数，也没有设为项目默认。
- 隔离场景 `Assets/Game/Development/Windward/WindwardS3ContractProbe.unity`；配套 `WindwardS3ContractProbeConfig.asset`。从项目白盒复制，只有 100 米平地、既有相机/玩家入口；P03 在本次场景事务内增加一面临时高墙，结束即释放。
- 工具 `Assets/Game/Module/WindwardPlayer/Editor/WindwardS3ContractProbe.cs`；入口菜单 `Windward/Diagnostics/S3 T03 Contract Probes`，或 Edit/FrameworkScene 下调用 `WindwardFlagAcceptance.LaunchS3ContractProbe()`。可用参数 `P02`、`P03` 过滤。
- 正式 Play→Main→独立场景事务；合成键盘输入经过真实 Input System 和玩家驱动，物理步约 `0.02s`，目标渲染 120 FPS。不是实际设备验收，不声称全程稳定 120 FPS。
- 仅调用公共 `PlayerLaunchTarget2D.TryLaunch`，owner 使用当前已启用的项目 actor；未增加蘑菇/蒲公英 Runtime、机关触发器、第二个物理驱动，也未反射写资格、传送玩家或直接赋刚体速度。
- Mountain 只读。旧规则以源代码及既有迁移目录为证据，本轮未运行旧 Unity 工程；载具侧和原关卡组合路径仍未实测。

## P02：竖直保持期间无法继续水平控制

旧项目证据：

- `Mountain/Assets/Script/PlayerControl.cs:162` 的固定步先执行 MoveControl，再执行 JumpControl。
- `PlayerControl.cs:775` 开始的 `isMashJump` 保持段，仅在 `!isUP` 时覆盖 X；向上发射始终覆盖 Y，水平输入/惯性仍执行。挥旗被弹射打断的对应分支也保留该规则。
- `Assets/Script/Machine/MashroomControl.cs:64` 上蘑菇设置 `isUP=true`；`DandelionControl.cs:123` 中央区同样设置 `isUP=true`。
- 上蘑菇 Y20、帧参数12；源码计数从0且 `<=12`，名义13/60秒。蒲公英中央区 Y15、帧参数10，名义11/60秒。请求时长的20ms量化不能伪称与旧端到端触发相位完全一致。

最小复现（左右镜像）：

1. 按 A/D+Space 起跳并达到 X=±10；仍在空中时发起下面请求。
2. 立即按反方向，保留固定步输入及速度记录。

```csharp
target.TryLaunch(actor, new LaunchRequest2D(
    sourceId, new Vector2(currentX, 20),
    LaunchMode2D.ConstantRise, 13f / 60));
```

实测：请求 Accepted；0.02～0.20秒内连续10个观测步，原始反向键为真，输入适配 X=0，自身水平速度仍为原方向±10，Y保持20。约0.22秒到期解除后水平控制才恢复。**保留初始 X 不等于保留水平控制。**

对照：

- 无弹射的普通空中反向，朝原方向投影的 X 从10降到-0.8（0.18秒），说明当前方案与输入能正常反向。
- `InitialVelocity` 发射后也能反向，但 Y 从19.411逐步降到14.114（前0.20秒）；不能代替整段恒速上升。

真实接口定位：

- `Assets/Game/Module/Entity/LaunchRequest2D.cs` 只有 Mode/Velocity/Duration/End/Interrupt，无保持轴或输入策略。
- `PlayerLaunchTarget2D.cs:42` 对 ConstantRise 强制 `lockInput=true`。
- `PlayerExternalMotion.cs:121` 抑制输入；`:220` 强制覆盖 X，随后覆盖 Y。

所需契约：公开、可选的“仅保持竖直速度且水平继续原控制/惯性”的弹射策略，单一物理提交，环境风和承载贡献仅合成一次；侧向蘑菇仍可显式保持双轴。可采用轴掩码、独立策略或等效公开设计，不能让消费者每帧重发请求或覆写 Motor 私有状态来模拟。载具竖直弹射还需保留自身水平风驱处理；该载具要求来自旧源码，**本轮只确认了玩家侧缺口**。

## P03：弹射成功后未恢复首次贴墙直跳资格

旧项目证据：

- `Assets/Script/Machine/MashroomControl.cs:73,89`：玩家成功触发上/侧蘑菇，都设置 `isCanWallJumpY=true`。
- `DandelionControl.cs:116,131,148`：三个玩家分区同样刷新，不要求先落地。

最小复现（左右墙分别）：

1. 真实按键接墙，朝墙+Space 首次直跳，实际进入直上分支，`VerticalAvailable=false`。
2. 松跳但不反向，避免旧规则允许的早期反向转换刷新。回墙后松方向，进入空中 Fall。
3. 在不落地情况下发起 Y20、13/60秒 ConstantRise 请求，实际返回 Accepted 且 Accepted 事件仅1次。
4. 等弹射结束并再次贴墙，朝墙+Space。

实测：成功回调时及弹射结束后 `VerticalAvailable` 仍为 false；下一次墙跳左墙为 `(15,14)`、右墙为 `(-15,14)`，仍是向外分支。旧规则此时应恢复首次朝墙直上，即 X=0。全程未落地，随后禁用诊断墙让玩家自然落地，资格正常恢复。

负例：owner=null 返回 Inactive；已有持续弹射时使用 RejectWhileBusy 返回 Busy；二者都不通知 Accepted，也不刷新已消耗资格。它们目前行为正确，未来扩展须保留。

真实接口定位：

- `PlayerWallMotion.cs:13` 的 `VerticalAvailable` 只读；`:31` 用它选择分支。
- 当前只在地面 Observe（`:45`）或配置允许的早期反向转换（`:69`）恢复；`:94` 的 Cancel 不恢复。
- `PlayerExternalMotion.Register` 调用 Wall.Cancel，但 T03 接受流程没有可选刷新契约。

所需契约：来源可声明“成功弹射时刷新首次贴墙直跳资格”的公开策略。只有已接受的有效请求生效，最好在 Accepted 回调前完成、明确同一步可见性；Busy/Inactive、失效 owner 不刷新。默认保持旧 T03 行为。不得通过重建玩家、假装落地、反射写资格或修改全局墙跳配置实现。

## 报告与采样修正

- 首轮 [050003 原报告](evidence/s3-t03-probe-20261020-050003.txt) 保留：左右 P02/P03 均复现；左侧“无弹射对照”的渲染观察器在0.10～0.18秒间跳过采样，反向样本仅6个，未达到要求7个，整体报告如实为 FAILED。该失败不是移动故障。
- 修正为 LastFixedUpdate 逐物理步采样，不降低阈值；P03 观察也改为逐物理步并去重。只补跑受影响对照与增强的 P03 观察，见 [050219 定向报告](evidence/s3-t03-probe-20261020-050219.txt)。
- 每个报告旁有 `-P02-*.tsv` / `-P03-*.tsv`，包含时间、位置、速度、原始左右键、输入适配 X、弹射状态、墙跳资格/分支、支撑和叶状态；`evidence/short-edge/` 保存完整 Motor 物理轨迹。
- [观察器修复记录](evidence/s3-t03-probe-harness-repairs.txt) 还保留首次编译的委托类型错误及修正；不删除失败证据。
- 汇总、原始文件哈希和来源保护见 [机器可读证据](evidence/s3-t03-contract-summary.json)。
- 保护核验：342份玩家/Entity契约、项目 Runtime 与候选文件哈希未变；113份 Mountain 目录来源和9份已审阅旧脚本与前次证据一致。
- 报告首行 `OBS candidate=...OrdinaryJumpCandidate` 是复用调度器的初始值；随后 `DIAGNOSTIC approved scheme=...WaveTrajectoryCandidate` 才是本组在进入场景前选定、实际冻结的完整方案。未运行旧普通跳候选作为本组被测配置。
- 诊断“执行完成”只表示能够可靠复现，不等于缺口已修复或玩法通过。
- 最后已恢复原160米键盘人工白盒，Play中玩家正常运行、观察器继续写入；编译结束，Console错误/警告查询0条，见 [编辑器收尾状态](evidence/s3-t03-final-editor-check.json)。未要求用户反复退出重进。

## 维护交付与验证要求

1. 在框架/模板维护流程实现通用契约，给出版本、内容 hash、公开 API/可配置路径、默认值、冻结与清理语义、正式消费升级说明及自动回归证据。Windward 不私改 PackageCache、框架仓库或模板内部实现。
2. 按实际设计把新配置纳入需要的 Validate/Copy/Compare/Capture/冻结路径；无选择的新请求和既有资产保持兼容。禁止全量部署覆盖消费方本地工作。
3. P02：左右初速、松键/反向、无风/单风/相反风、多来源、承载/离台；Y20与Y15保持段、到期继续/停速；核对每步水平曲线和Y保持，环境项只加一次。双轴侧弹默认行为不能改变。玩家与载具分开给证据。
4. P03：先消耗资格，空中接受弹射后再次朝墙直跳；左右、上/侧发射、连续重复触发、同帧请求顺序、落地与早期反向转换；Inactive/Busy/禁用或销毁 owner 无副作用，Accepted 精确一次且刷新顺序明确。
5. 交叉回归必须保留 Windward 当前移动速度与地空惯性、普通长短跳上升/下降曲线、已认可地面旗跳、空中挥旗准备→自动回弹→进入自有风场轨迹、墙滑和墙跳分支。不因新弹射选项改变普通动作默认规则或共享重力。
6. 弹射替换、旧 owner 隔离、暂停、死亡/退出、顶棚碰撞、瞬态快照禁采需要覆盖；按目标30/120/240与实际帧率、固定步长记录，不用目标帧率代替实测。
7. 模板侧验证通过后 Windward 才走正式消费升级、候选回归及原路线验证。S2 听感和阶段门槛独立保留；S3 未提前接线/签收。

## 可直接转发给维护对话

请处理 Windward 的 T03 后续契约缺口，引用 `C:\Users\wuyu\My\Windward\docs\implementation\S3-T03-axis-wall-qualification-gap.md`，对应 S3 接入方案 P02/P03。当前 Unity6000.5.4f1、Ember0.20.3、platformer-2d0.8.0。已用独立最小场景与当前认可完整方案、真实 Input System/物理步复现：①向上 ConstantRise(Y20,13/60秒) 接受后，反向键已收到，但输入X被抑制，发射初始X=±10被逐步保持；InitialVelocity虽可反向却无法保持Y。旧上蘑菇/中央蒲公英在保持Y时仍执行水平控制。②先消耗首次朝墙直跳资格，不落地成功弹射，再朝墙跳仍得到向外(±15,14)，旧蘑菇/蒲公英应在触发成功后恢复该资格。左右均复现，原始报告、输入/速度/资格轨迹与失败采样修正均见交接单。

请通过正式通用契约提供可选的按轴保持/水平控制策略，以及成功接受弹射时刷新首次墙跳资格的策略；明确回调顺序与拒绝无副作用，默认兼容。不要要求 Windward 每帧覆写玩家速度、反射资格或重建玩家。重点证明当前移动惯性、普通长短跳、地面旗跳、完整空中挥旗回弹/进入自有风场、墙滑墙跳均不回归。按交接单补左右/输入/风/承载/生命周期/快照/多帧率矩阵，玩家与载具分别验证；交付正式版本、内容hash、公开接口说明、测试报告和安全消费升级步骤。Windward 仍在 S2 出口核对，听感稍后确认，手柄暂缓；本次只是缺口诊断，不构成 S3 接入或验收，也未授权覆盖本地工作、提交、推送或发布。
