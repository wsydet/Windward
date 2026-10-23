# 螳螂/云多轮自然回位与生命周期（2026-10-22）

沿用Ember0.21.2/platformer-2d0.11.1及冻结WindwardWaveTrajectoryCandidate。原房间独立Presentation候选，同一玩家会话各3轮，合成键盘；不调用RequestReturn、BeginPresentationReturn、Animator.Play，不直接注入风或修改寿命。

螳螂每轮实际键盘登乘/离开/二次登乘/离开，验证1次离开不回位，2次有效登乘计数后自然回位。云每轮实际D/J出旗，原风触发CloudStarted并按原240/60秒寿命自然回位。第0轮正常，第1轮自然回位中暂停200ms，第2轮原点动画事件后但再生完成前整对象停用200ms再启用。分别验证事件唯一、碰撞恢复、状态清理、位置及之后无额外回位。显式回位旧诊断不计本专项通过。

## 首次061529

2标签1通过1失败，CLEANUP COMPLETE=True。

Cloud三轮自然流程全部通过，108.321FPS（目标120、fixedDelta约0.02）。三次实际出旗，GeneratedCount1/2/3，原点与回位完成计数1/2/3；暂停冻结、停用无晚事件、恢复后自然动画继续、全部碰撞恢复，最后30步无额外回位。返回位置151.5,32.42含原云初始点头偏移。不再重复Cloud已通过标签。

Mantis正常/暂停两轮通过，第三轮原点事件后停用恢复卡住，89.405FPS。origin=3、return=2、Returning持续true、SitCount=2，未完成再生，完整TSV/报告保留。当前Mantis未开启Animator.keepAnimatorStateOnDisable；Back事件已将_started清false，重启Animator丢失已进入的回位/再生阶段，无法接着发ReBirth。产品修复只将已有Cloud的公开keepAnimatorStateOnDisable=true也用于Mantis，保留原控制器/动画事件/运动参数，不调用显式回位补救。

修复前脚本备份.utmp/carrier-presentation-pre-natural-fix.cs.txt。修复仍需编译及Mantis专项复验；不以两轮子集宣称三轮通过。

## 修复后061952 Mantis通过

仅重试product-natural-cycles-Mantis，1/1通过，75.210FPS，fixed约0.02，合成键盘，CLEANUP COMPLETE=True。3轮均实际两次有效登乘和离开，自然触发；单次离开不回位，SitCount分别1/2，回原点和完成计数逐轮1/2/3。第三轮已发Back原点事件后停用再启用，继续原动画完成ReBirth，无重复原点事件、卡住或残留禁碰撞。最后30步计数稳定，无额外回位。

Cloud沿用061529三轮通过，不重跑。共3次标签尝试2通过1失败，失败原样保留。Mantis三轮GeneratedCount=0，验证自然登乘计数触发；不是多轮受风移动的完整房间路线。Cloud三次真实出旗及原寿命触发独立成立。暂停和停用仅为诊断扰动，不计S4死亡/复活/保存或安全区业务。

生产代码仅WindwardCarrierPresentation.Awake对Mantis也保留Animator停用状态。无运动参数、源控制器/事件时间、地形、PackageCache修改。82既有方案/配置/输入hash全匹配。最终Console错误0、编译完成，退出Play回FrameworkScene。Mountain只读，无提交、推送或部署。

## S3仍独立待验

- Mantis多轮真实受风位移与原路线接力，及其他原房间/侧弹/蒲公英载具组合未覆盖项。
- 活跃受风/弹射期间的owner替换或销毁、受击、退出/场景切换等交叉生命周期，不能以本轮回位中暂停/停用替代。
- 更多实际帧率/物理步长证据；本轮目标120并非稳定120实测。
- 原美术朝向、动画和声音的人工确认；手柄暂缓。
- S4完整死亡/检查点/存档恢复属于后续依赖，未提前计入完成。

P04-D01旧四个具体复现已关闭，不能重新列为当前阻塞；P01/P04整体与S3总门槛仍未签收。
