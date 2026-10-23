# S3 P05：载具动画、复位事件与子资源证据

2026-10-20。本轮继续独立静态迁移工作；S2听感待确认、手柄暂缓，正式S3未接线或签收。当前实际消费仍为Ember 0.20.4、platformer-2d 0.9.0；本地框架仓库也未出现高于该版本的新交付。本轮未修改玩家手感、Unity资产或Mountain。

## 实际引用闭包

[迁移目录](../../Migration/Mountain/s3-platform-animation-catalog.json)从既有机关实例的有效Animator配置出发，按GUID/fileID解析，不按文件名猜测：

- 森林5台机器、山顶6朵云，共11个实例；保留实例ID、世界位置、Animator来源/覆盖与两个碰撞盒的来源引用。
- 2个Animator Controller、9段实际使用的AnimationClip；保存完整状态、条件、AnyState边、退出时间、Write Defaults、中断策略及曲线键帧。
- 5张图片、36个实际被动画引用的Sprite身份；每项包含旧GUID/fileID、名称、矩形、枢轴、PPU及过滤模式。
- 5张图片和对应元数据证据已存在于此前视觉迁移目录，本轮逐项校验一致并复用，没有重复复制或覆盖。
- 实际9段动画的11条运行曲线全部绑定SpriteRenderer（classID 212）。没有Transform位置/缩放、Rigidbody2D或BoxCollider2D曲线。

`Cloud-*2`等同目录变体不在这11个实例的Controller引用闭包内，不能把其中的缩放曲线误算到实际云表现。所有实例的`m_ApplyRootMotion=0`，这也是来源配置，不是新项目接线结果。

## 森林机器：隐藏、回位与重新开放并非同一时刻

实际控制器为`Assets/Anim/MachineOne/collider.controller`：

1. 默认`machine-idle1`，Times等于1转`machine-idle2`，等于2转`machine-idle3`；这些转换不等待退出时间。
2. AnyState在`isBack && isStart`时进入`FadeOut`；转换时长0，禁止转入自身。
3. `FadeOut`在本地动画时间0.4秒关闭SpriteRenderer，0.51666665秒调用`Back`，到0.6666667秒的退出时间进入`FadeIn`。
4. `FadeIn`在本地时间0.46666667秒调用`ReBirth`，0.48333335秒退出到`machine-idle1`。

`Back`只将位置改回`startPos`并清`isStart`；`ReBirth`恢复自由状态、清返程和次数、设置离台标志并启用全部BoxCollider2D。源码位置见`MoveMachineControl.cs:269`与`:275`，正文已保存在[回调目录](../../Migration/Mountain/s3-contact-rule-catalog.json)。

这补强了前次结论：动画没有连续位置/速度驱动，也没有给返程阶段增加“运动必为零”的保障。原`FixedUpdate`中StateCheck之后仍有SpeedCheck/Jump，不能因有FadeOut动画就忽略这些后续发令。隐藏发生在回位事件之前，也不能将“开始返程”“图片消失”“回到起点”“重新可站立”合并成一步。

两个Fade片段的来源LoopTime均为1，但退出边的HasExitTime=1、ExitTime=1；因此仅凭循环标志也不能断言正常流程会反复调用事件。中断、重入、丢事件和重复事件仍需运行验证。

## 山顶云：关闭显示不等于关闭第二个碰撞盒

实际控制器为`Assets/Anim/Cloud/CloudAnim.controller`：

1. 默认`Cloud-idle`，`isMove=true`进入`Cloud-move`。
2. 从`Cloud-move`在`isCanMove=false`时进入`Cloud-disapear`。图中没有从idle直接到disapear的边，不能假设任何状态下禁用都立即走相同视觉链。
3. disapear在本地0.5秒将SpriteRenderer的`m_Enabled`设0，并调用`RebirthPosChange`；片段0.6666667秒退出到rebirth。
4. rebirth用0至0.33333334秒的alpha曲线从0到1；末端调用`EndRebirth`并退出到idle。

`RebirthPosChange`改位置为`rebirthPos`，保持`isCanMove=false`；`EndRebirth`恢复`isCanMove`并启用单个缓存的`bc`。源码分别位于`CloudControl.cs:152`和`:158`。

云的两个实体BoxCollider2D都在Prefab中启用；脚本只缓存一个BoxCollider2D。现在已排除“实际动画额外关闭了另一碰撞盒”这一解释：该`m_Enabled`绑定目标明确是SpriteRenderer，全部实际片段中没有碰撞盒动画曲线。**尚不能把这个静态结论写成玩家一定会在不可见云上站住**；另一个盒的实际接触、单向效应器、瞬移和回调相位仍需运行证据。

全部状态Write Defaults为1；显示恢复需要结合动画状态评估，不能把它解释成全组件复位。云消失/重生片段LoopTime为0。事件时间是片段本地时间，不保证与固定物理步或墙钟精确对齐；同一动画采样内显示曲线和事件的实际执行先后也未测。

## 后续接线约束和验证

原场地准备已补齐：[10份原载具房间数据包](S3-carrier-original-room-packets.md)保留双云、跨房检查点范围、Tile生成点与贴纸相对位置。它们是静态构建输入，不是已运行的白盒或P05通过证据。

维持[原接触规则核对](S3-P05-contact-source-audit.md)的P05待验项，并补充：

| 项目 | 必须记录的行为 |
| --- | --- |
| 机器完整返程 | 开始返程、两个盒关闭、图片隐藏、Back、ReBirth与两盒恢复各自的时钟；同时记录风/弹射继续存在时的实际位移 |
| 云完整到期 | 两盒分别是否启用、SpriteRenderer开关/alpha、回位事件、恢复事件；到期前处于idle或move分别覆盖 |
| 中断与重入 | 动画暂停/恢复、owner失效、再次触发、事件遗漏/重复；不能让视觉事件多次提交同一复位 |
| 回位承载 | 回位前解除旧支撑，避免乘员被瞬移携带；须使用正式支撑契约，不私改玩家内部字段 |
| 三关原路线 | 用原实例位置与跨房间触发范围验证可见行为，尤其是云到期仍有玩家或风接触的时刻 |

上述是接线前的证据要求，不是本轮已实现功能。完整死亡/检查点复位事务仍归S4。P01载具自身碰撞与P04 StopVertical到期结算交接仍开放，不用静态动画证据代替契约修复。

## 验证和证据范围

[可复跑工具](../../Tools/Build-WindwardPlatformAnimationEvidence.py)使用系统Python/PyYAML，仅向Windward的Migration与evidence目录写入；[审计结果](evidence/s3-platform-animation-audit.json)记录：

- 113份既有机关来源、32份本次动画/图片及meta来源SHA一致。
- 111份既有受保护的玩家方案、配置和相关文件SHA一致。
- 36个Sprite身份全部唯一解析，已暂存图片与meta证据逐项哈希一致。
- 11实例、2控制器、9片段、4个复位事件以及仅SpriteRenderer曲线的结构断言通过。

首轮工具把整数标志`m_HasMotionFloatCurves`误当曲线数组，已修正为只枚举数组并单独保存标志；[首次失败记录](evidence/s3-platform-animation-parser-first-failure.txt)保留。它是静态工具解析错误，不是Unity运行失败。

收尾只读查询：Windward MCP可用，FrameworkScene处于Edit，未编译中，Console error/warning查询返回0条。资源状态仍报告external_changes_dirty；本轮未请求Refresh，也未执行编译、Play或构建，不能将这次查询记为新增编译/运行验收。
