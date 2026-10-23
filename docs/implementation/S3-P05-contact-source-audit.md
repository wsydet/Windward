# S3 P05：乘员接触与云风向来源核对

2026-10-20。静态工作，不是机关接线或Play验收。Mountain只读；现有移动、普通跳、挥旗与特殊跳保持。S2听感待确认，手柄暂缓。

[实例与源码目录](../../Migration/Mountain/s3-contact-rule-catalog.json)覆盖森林5台机器、山顶6朵云，保持既有稳定ID、父级路径、世界位置和参数覆盖；同时关联22个碰撞盒。脚本以UTF-8/GBK实际解码读取PlayerControl、MoveMachineControl、CloudControl，按方法抽取精确行号与正文。113份来源目录哈希重新校验一致；[可复跑工具](../../Tools/Build-WindwardP05Evidence.py)和[审计](evidence/s3-p05-source-audit.json)随数据保留。

## 机器：计数并非单纯“每次上车+1”

| 分支 | 来源事实 | 重建约束 |
| --- | --- | --- |
| PlayerControl.OnCollisionEnter2D | 自由状态、Machine、接触法线严格等于up，isLeave且isOnGround时先清isLeave，只有tempLeaveCheck才加次数 | 短离台后有效Enter可能不计数；随后Stay看到isLeave=false，也不补计 |
| OnCollisionStay2D | 还要求机器中心低于玩家中心0.5；相同上表面/地面条件下，isLeave→false直接sitTimes++，没有tempLeaveCheck门槛 | 不能把Enter的延迟条件套到所有Stay路径，也不能假定实际每次接触都有相同回调顺序 |
| OnCollisionExit2D | 任何Machine碰撞退出即清地面/平台速度，isLeave由false改true并置isStart | 没有按仍有效的碰撞体接触集合判断；一个盒退出、另一个盒Stay可能使计数再次增加，实际触发频率待测 |
| StateCheck离台计数 | rLeaveFrame从0开始，`<=tempLeaveFrame`时加1，下一次进入`>`分支才开放tempLeaveCheck | 参数10/20对应第12/22次StateCheck才开放；不是10/20个端到端实测物理帧 |

森林 `(254.5,180.5)` 实例保留20，其余4台保留10。源码步长1/60下，第12/22次调用对应名义0.2/0.3667秒；从Exit发生到开放的墙钟时间还受回调相位影响。新项目物理步0.02秒的适配仍需真实路线验证，不能直接将这些推导写成验收时长。

还有一项需要纠正初始方案措辞：机器的FixedUpdate顺序是读刚体→StateCheck→Gravity→SpeedCheck→Jump→提交。返程时StateCheck确实清Velocity并关闭所有盒，但后续SpeedCheck仍可因风写回X（例如windDiff=8时写2），Jump仍可在isJumping时覆盖X/Y。因此“返程状态必然完全停止运动”不是旧代码保证。新项目不能仅依照该简化描述宣称完美还原；应结合动画和原路线观察区分可见行为与实现残留。

ReBirth恢复isFree/isBack/sitTimes/isLeave与所有碰撞盒，但并未显式清全部离台计数或弹射字段。初始点复位业务仍按既有S4职责处理，不在本轮改控制器或提前实现死亡事务。

## 云：方向、计时和脉冲

- OnTriggerStay逐回调写Dir，不根据强弱优先；同一个风的右/左判断是两个独立if，若两标志都为true，则后执行的左覆盖右。多个反向风的最终Dir依赖实际回调先后，当前没有旧版运行顺序证据。
- 满速时 `abs(vx)==4` 不进入加速或超速钳制分支。反向风改Dir及显示朝向后，水平速度仍可能保持原方向。未退出的云也不会因风全部离开立刻停下，因为没有对应OnTriggerExit停机逻辑。
- rFrame达到240的那一步先执行SpeedChange，之后才清isStart并禁用缓存的bc；这一步X可能仍为4，下一次非启动步才清X。0.5秒死亡延迟可被Update重复排队；新项目已有“一次转换令牌/超时保障”要求，不能把多个旧协程照搬为多个复位事务。
- 11个载具实例各有两个实体碰撞盒。机器用GetComponents遍历；云只用GetComponent缓存一个盒，消失/恢复只操作该引用。因此不能写成“旧云到期已禁用全部碰撞”。另一个盒的实际接触与单向平台效果仍需运行检查。
- 云首次固定步的默认无乘员、offIt=false、isCanDown=false，会走Y=+10分支；次步归零。它可能有启动上浮脉冲，不能把所有+10都解释成实际离台。
- 上/下车脉冲还受共享计数i影响：上一物理步已有脉冲时，本步先设置的相反脉冲会被`i>=1`清零。连续两步的上下车未必产生对称的±10位移。
- 挥旗时isCanDown取自玩家回调；true时不更新onIt/offIt的主体分支，但i的归零逻辑仍执行。解除挥旗后的接触恢复必须单列用例。

这些均为带前提的源码分支推导，不是观察过的Unity结果。目录中12条推导均为`unityExecuted=false`，本轮未运行旧Mountain。

## 接线前待验证清单

动画补核（2026-10-20）：已沿11实例的真实引用解析2控制器/9片段/36个Sprite身份。所有运行曲线仅绑定SpriteRenderer，未发现动画关闭云第二碰撞盒或接管机器位置/速度；回位依赖Back/RebirthPosChange事件。精确事件时刻、转换边及待验边界见[动画与复位证据](S3-P05-platform-animation-audit.md)，仍为静态结论。

1. 原实例两个盒及边缘法线：正常Enter→Stay、仅Stay形成有效支撑、一个盒Exit而另一个仍接触；记录完整回调、isLeave、tempLeaveCheck、sitTimes。
2. 10/20参数短离台边界，起始等待、挥旗期间接触变化、二次离台返程；不要擅自合并差异或改变原实例位置。
3. 云从静止/未满速/满速分别遇左右相反风，重叠风次序、最后风离开、消失期间风继续接触。
4. 初始化、正常上/下车、相邻步快速上下车、挥旗时抑制、解除后的脉冲，分别记录目标步长和实际位移。
5. 到期/死亡/动画中断的全部碰撞盒状态、事件次数及复位结果，独立确认旧版可见行为；产品完整死亡复位链仍归S4。

本轮没有决定应保留哪些潜在旧实现问题，也没有增加新玩法优先级。明确规则继续按既有决定还原；若运行证据表明修正会改变已确认产品规则，再集中提出具体取舍。
