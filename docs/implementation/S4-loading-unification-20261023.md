# S4 死亡遮幕统一（2026-10-23）

状态：Ember 0.21.4 公开 Curtain 会话已正式接入；18 项受影响专项通过，最终黑色条带版本已获用户人工签收。现场已释放，S4 收束，见[S4 最终收束与 S5 接续](../archive/stages/S4-final-and-S5-handoff-20261023.md)。下文“待确认”段落保留交付当时范围。

## 实际版本与接线

- Unity 6000.5.4f1；用户已更新的 Ember 0.21.4，实际包 `Library/PackageCache/com.ember@7386190aade0`。本次没有升级、模板部署或修改框架缓存。
- platformer-2d 0.11.1、封存 hash `22dd884949be5e2697a2606d5da00c46`；认可方案不变。[82 项保护核验](evidence/s4-curtain-protected-20261023.json)全部一致。
- `WindwardLife` 使用 `EUIManager.BeginCurtain(GamePages.EUILoadingPage)`，持有本次 `EUICurtainSession`。旧 `EUIWindwardRebirthPage` 不再打开，原资产及历史证据保留。
- 死亡前段 0.53333336 秒后闭幕，等待 `Covered` 和原安置门槛 1.3333334 秒，才执行原 T04 `RecoverAsync`。恢复仍在同一场景内，未改成卸载重载场景。
- 内层恢复 Completion 完成并释放事务暂停后，在复生时钟 0.2 秒开始 `RevealAsync`，与原复生隐藏／动作阶段并行。原声音、一次冲量、死亡计数及复生控制门槛保留。
- 非缩放 Curtain 时钟避开内部恢复暂停死锁；`GameSettingsState` 将用户暂停显式传入 `WindwardFlowModule.SetUserPaused` 和所属 Curtain。计时器同时区分用户暂停与恢复事务。
- 会话退出取消／Dispose 本次 Curtain；恢复异常进入 Faulted、停止玩家会话，不保存失败快照。异常终止路径本轮未做故障注入，不宣称异常全覆盖。

## 参数与正式资源

复用现有 `EUILoadingPanel.prefab`，通过 Prefab contents / SerializedObject 设置其公开面板配置并保存。没有重复创建页面，没有改绑定结构或重生成框架页面。

| 参数 | 当前值 |
|---|---|
| 进度条／百分比 | 均关闭 |
| 模式 | Custom、固定 3 列、Lines 水平分组 |
| 闭幕／揭幕 | 0.75／0.6666667 秒 |
| 错开 | 0.08 秒 |
| 方块 | 黑色、不使用纹理、缩放恒 1、透明度恒 1、旋转 0 |
| 位移 | X EaseInOut 从 3 个块宽到 0；Y 为 0 |
| 死亡会话 | SkipFakeProgress / SkipCustomTransition=true |

1920×1080 下框架生成 3×3 方块，同排拼成横向条带；它不是原版三条等高长矩形，退出使用框架反向曲线。该差异交由人工观感确认，不能称为像素级还原。配置作用于共享 Loading，普通转场也使用这一样式。

公开 `EditorPlayEnterPreview` 本轮在加载的 Prefab contents 上成功执行并取得中段位置采样，见[预览证据](evidence/s4-curtain-preview-20261023.txt)。历史 0.21.3 预览空引用仍保留在[契约缺口记录](S4-loading-contract-gap-20261023.md)。

## 增量验证、失败与修复

首次脚本编译发现测试中 sceneUnloaded 委托类型 CS0029，已从 Action 修正为 UnityAction；不将首次编译称为通过。

1. [首次运行失败](evidence/s4-curtain-20261023-205356-52589d.json)：闭幕暂停时生命时钟仍推进。补充显式 UserPaused 门槛，避免同帧已有 deltaTime 继续推进。
2. [第二次失败](evidence/s4-curtain-20261023-210358-662cbe.json)：揭幕启动帧的池化方块重排被断言当作暂停中的运动。修正测试在阶段布局完成后取基线，没有为适应测试改写框架动画。
3. [最终专项](evidence/s4-curtain-20261023-211400-ef7977.json)：18 项通过、errors=[]。闭幕和揭幕暂停时几何 maxDelta=0，计时、死亡和复生时钟均冻结；只有一层框架 Curtain、无旧页和进度显示；覆盖安置期间正常释放内部暂停；死亡不卸载场景；复生节奏、一次声音／计数及释放正确；安全区恢复停表；取消释放所属 Curtain；随后森林普通 Loading 正常，新玩家无泄漏。

同名 `.cover.png`、`.reveal.png` 保留实际截图。截图和 18 项报告使用调整前的灰色方块；之后仅将颜色改为黑色，并将普通退出时长明确为 0.6666667 秒（死亡会话本来就覆盖为此值）。已通过 MCP 刷新并读回 RGBA(0,0,0,1) 与退出时长；最终视觉由本轮人工入口确认，未重复跑业务专项。

最终代码主动编译完成记录：2026-10-23T21:09:27.0165734+08:00，错误 0；域重载后 Assembly-CSharp MVID `c64e350e-212e-46be-b473-bfb2cf1690b1`，scriptCompilationFailed=false，非编译／非更新；最终 Console 0 错误／0 警告。此后没有再改 C#，仅上述 Prefab 参数已刷新读回。

所有编译／Play 临时断连均按框架正式规则等待后查询同一 Windward，恢复后读取原任务状态，未重放启动操作。未使用 Editor.log、BatchMode 或 dotnet 替代验证。

## 待人工与未覆盖范围

使用现有 `Windward > Acceptance > S4 Keyboard Manual`，隔离存储，保留 Play。重点观察黑色条带闭合／展开、复生动作和控制恢复、暂停续播、无双遮幕／进度文字；此前已签收房间背景和 BGM 无需重复全验。

自动暂停专项调用与设置状态一致的公开用户暂停信号和 PlayerModule.Pause，未以实际点击设置 UI 代替验证。恢复慢路径未注入延迟，异常终止未做故障注入。手柄、S7 全路线及原解法、S8 Windows 构建和完整 A01—A19 仍不在本次范围。


## 最终人工签收

2026-10-23 用户明确确认「死亡遮幕和 Loading 统一后的人工验收通过，现场可释放」。适用于 212112-38bcf2 人工会话，包含最终黑色参数。已通过 MCP 退出 Play，实时核对 FrameworkScene、非编译／非更新、Console 0 错误／0 警告。没有重跑专项，也没有修改代码或资源；未覆盖项按原范围保留。
