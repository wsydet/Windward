# S4 死亡 Loading 统一：公开契约缺口与参数试验

> 当前状态（2026-10-23）：用户已确认死亡遮幕与框架 Loading 统一后的人工验收通过、现场可释放。S4 键盘范围含统一版本已收束，S5 依赖就绪；实际 Ember 0.21.4 / Unity 6000.5.4f1，模板 0.11.1/hash 不变。见[S4 最终收束与 S5 接续](../archive/stages/S4-final-and-S5-handoff-20261023.md)。下文历史状态、失败及评估保留，不代表当前阻断。

状态：实施前核对发现约束冲突，统一版本未落地。上一轮“无需先补框架能力”的判断过宽，现更正为：隐藏进度和一般过渡可复用；保留已认可的死亡/复生时序与暂停行为尚缺公开控制能力。已签收S4基线不撤销。

## 参数尝试（真实执行，但预览失败）

通过Unity MCP加载现有EUILoadingPanel Prefab contents，仅修改临时contents并在finally卸载，没有保存正式Prefab。参数：Custom；固定列数3（1920×1080算法得到3×3）；Lines水平分组；进入/退出0.75秒；错开0.08秒；X/Y缩放恒1、旋转0、透明度1；X位移EaseInOut从3个方块宽到0，其余位移0。目标是让同一行的3个方块拼成条带横向擦入。

调用公开EditorPlayEnterPreview失败：NullReferenceException，EUITransitionBlock.EnsureGrid第437行 → GetOrder第514行 → EditorPlayEnterPreview第821行。_containerRect仅在Awake设置；PrefabUtility.LoadPrefabContents后调用公开预览时未初始化。未反射调用Awake或写私有运行时字段。没有得到有效中途采样/截图，不称作外观通过。错误不是C#编译错误，也不是已运行死亡业务失败。

复现：加载原Loading Prefab contents，取得EUITransitionBlock，设置面板参数，调用EditorPlayEnterPreview；正常finally卸载。建议预览入口自身确保RectTransform初始化，保留运行时初始化语义。可在框架维护端直接验证Inspector预览及Prefab contents两条入口。

## 时间与恢复事务缺口（源码确认，未冒充运行复现）

- EUITransitionBlock.PlayTransitionAsync使用ignoreTimeScale:true；AnimateBlock使用SetUpdate(...isIndependentUpdate:true)。IEUITransitionEffect只有进入/退出/立即隐藏，无Pause/Resume/采样时钟/本次操作取消令牌；没有按本次效果拥有的公开Tween控制句柄。
- PlayerCheckpointRecovery.RecoverAsync持有PlayerModule.Pause（timeScale=0），恢复世界后等待RestoreCheckpoint的Completion，完成后才释放暂停。
- RequestInPlace经过默认Loading；Loading退出完成才释放HoldPresentation。因而直接把方块改成缩放时间会在内部恢复暂停期间卡住；仅维持非缩放又无法随用户暂停冻结死亡过渡。
- 现有项目遮幕按玩家DeathElapsed采样；复生是独立0.5秒隐藏+0.53333336秒动作阶段，玩家驱动暂停时冻结。原遮幕在恢复期间保持覆盖，恢复释放后与复生并行展开。直接删除它、依赖在Completion之前关闭的Loading，会提前揭幕，不能宣称保留同样节奏。
- RunWithLoadingAsync包装恢复可以提前遮挡，但若回调等待被自身展示持有的同一Completion会相互等待。只等待准备而不等待完成能避免此循环，但不能自动解决复生阶段与揭幕/暂停时钟关系，必须有明确所有权与阶段契约。

建议框架最小契约：可拥有、可取消的过渡呈现会话；明确Covered/Prepared或Committed/RevealFinished，允许恢复逻辑在覆盖下交接，而输入仍由游戏复生动作锁住；支持外部用户暂停与内部事务暂停的区分、可选时钟或公开采样/暂停控制；进入和退出时长可分别配置（目标0.75/0.6666667秒），不靠改私有字段。普通加载保持非缩放默认。也可由框架维护者提供等价公开组合方式，而非强制采用这些API名称。

增量复现/验收：真实接触死亡，仅1层Loading、无进度文字/条；闭幕后原位恢复且没有场景卸载；死亡一次计数与冲量；复生隐藏/动作/控制恢复时长不变；闭幕和揭幕各暂停0.15秒，恢复后继续而非跳到结束；内部恢复暂停不死锁；取消/退出释放所属Loading；普通出口一次加载正常。只运行这些受影响边界，不重跑S3或22项保存链。

## 本轮边界

未改动正式Prefab、业务C#、PlayerFeel、重力、风公式、框架或PackageCache；未使用私有字段绕过契约。只有临时SerializedObject面板参数试验，contents已卸载。没有新脚本编译需求，没有宣称新编译完成；没有打开“统一已完成”的人工现场。当前FrameworkScene编辑模式。待框架给出满足约束的公开能力/消费方式后继续实施，届时必须主动编译并取得完成记录，再打开人工入口。
