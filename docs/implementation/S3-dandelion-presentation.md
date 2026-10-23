# 蒲公英原表现与生命周期专项（2026-10-21）

## 追加：真实占位风散与离开再入

2026-10-21新增两项，最新均通过；本轮只改验收代码，未修改Runtime或认可方案。

- `dandelion-room-occupied-expiry`：原房间、原坐标、原尺寸，合成键盘跑跳进入受风关闭的第一株；真实占位时使诊断风到期。确认风已消失但触发仍关闭、视觉仍隐藏、接受数为0；玩家穿出过程没有新增墙/地支撑，离开后恢复。平均111.411FPS，目标120FPS，物理步0.02秒。诊断风被缩为2×2并主动到期，不能替代自然挥旗组合（此前另有通过证据）。见 [首次组合报告](evidence/s3-mushroom-20261021-022555.txt)。
- `dandelion-visual-real-reentry`：独立完整原Prefab，1.5×1.5原触发尺寸；双风依次消失、玩家占位延迟恢复、键盘离开再入后真实Trigger弹射，原表现接受数/冲量数均为1。首次组合失败因同步创建/清除风后只Yield当前帧尾，尚未让视觉Update消费受风状态；修正测试为等待视觉观察到活风，风散后等待NextFrame。未改运行逻辑。见 [修正时序后复测](evidence/s3-mushroom-20261021-022733.txt)。

首次失败保留，复测清理完成；来源和保护审计通过，蒲公英16个唯一标签最新通过，并非单轮全量。仍待其余原房间、完整关卡、载具P01/P04和S4完整复位；手柄暂缓，S3不签收。

## 追加：组件单独禁用的受风残留修复

新增 `dandelion-component-life`：独立实例置于诊断左向风，等到隐藏待机，再只禁用 WindwardDandelion 组件。首次 [20261021-022003](evidence/s3-mushroom-20261021-022003.txt) 失败于 `component disable clears stale wind presentation`：旧Update提前返回，未清理isDis、负向Scale和上一帧受风记忆。此路径不同于上一轮已通过的整个GameObject关闭。

修复仅在表现组件的宿主失效分支清除isDis、恢复视觉Scale并重置_wasWind；未改玩家方案、风公式或弹射参数。复测验证左风朝向、组件禁用清理、风消失后重启恢复idle、新弹射及单次订阅。[20261021-022133](evidence/s3-mushroom-20261021-022133.txt) 共7/7通过：新增1项，加三方向动画/CM3、原生命周期、自然风动画周期及原房间墙跳路线6项回归，清理完成。原路线平均113.271FPS，目标120FPS，物理步0.02秒。两轮原始报告均保留。

来源及保护审计再次通过，蒲公英现14个唯一标签最新通过。编译检查无错误，最终测试后退出Play；组件专项使用诊断风和公开进入入口，不能宣称完整关卡或所有真实碰撞组合通过。P01/P04、手柄及S3签收状态不变。

状态：独立玩家候选已接入原美术、动画与 CM3 输出，本轮4个新增专项及2个原房间回归全部通过。S3未签收，P01/P04载具边界不绕过，手柄暂缓。实际环境仍为 Ember 0.20.5 / platformer-2d 0.10.0 / Unity 6000.5.4f1。认可的 WindwardWaveTrajectoryCandidate 未改。

## 实际改动

- `Tools/Import-WindwardDandelionArt.py` 从只读 Mountain 迁入3张原图、7段动画和原控制器，共11份资产及meta；保留GUID和Sprite子资源引用。来源、目标、SHA256见 [导入清单](evidence/dandelion-art-sources.json)，Unity引用和事件检查见 [绑定报告](evidence/dandelion-animation-bindings.txt)。
- 独立 `WindwardDandelionCandidate.prefab` 添加 `OriginalVisual` 子对象和 `WindwardDandelionPresentation`。原控制器的位置曲线仅驱动视觉，不移动触发根对象；原房间两株继承该Prefab表现。旧原型Renderer禁用，备份在 `.utmp/dandelion-presentation-before/`。
- 成功接受弹射后，按左/上/右分区播放原动画；保留原 `Down` 动画事件。受风播放消失、隐藏待机，风散且占位解除后重现。新增WindDirection只供视觉朝向，不改变弹射数值或玩家手感。
- 按原Pugy预制体和旧控制代码接CM3：channel 1、Recoil、Uniform、0.1秒，向量分别(-0.5,0)、(0,0.5)、(0.5,0)。成功接受时发出，替换/禁用时清理自身尚存冲量。旧CM2和新CM3的Uniform枚举均为0，未误用Legacy模式。
- 原蒲公英代码及动画没有音效播放入口，本轮未添加额外声音。自然挥旗原有一次音效计数保持通过。

## 运行证据

[新增专项：4/4](evidence/s3-mushroom-20261021-021153.txt)：

- 左/上/右原动画状态和Sprite序列真实推进，重复进入不重复发射；方向向量正确，CM3监听器实际产生非零PositionCorrection，视觉动画未移动触发根对象。
- 同一玩家多个Collider去重，部分退出不重触发，最后一个Collider禁用后可清除旧占位；暂停动画时间不推进。
- 机关禁用后保持段/尾段清除，再启用只有一次订阅；销毁后清除当前owner策略。各例正式返回Main并清理合成键盘。

[原房间回归：2/2](evidence/s3-mushroom-20261021-021616.txt)：

- 双蒲公英原坐标→真实墙滑/墙跳→右台阶通过，真实接受各一次；平均109.417FPS，物理步0.02秒。
- 真实空中挥旗生成14×6风场，两株关闭并播放disappear→disIdle；跳跃输入弱化、自然到期，appear→idle通过。代码中的状态等待超时会使该例失败；报告中的完整周期通过表示所有等待已完成。两株根位置不变，未额外生成风或弹射；平均87.107FPS，物理步0.02秒。
- 输入为合成键盘，目标120FPS不代表稳定实测120FPS。两份报告均 `CLEANUP COMPLETE=True`。本轮无新失败；此前原通路两轮失败记录继续保留，见 [原房间记录](S3-dandelion-original-room.md)。

## 保护与剩余边界

`Audit-WindwardDandelion.py` 校验113份旧机关来源、原房间来源/层矩阵，以及11份美术源和目标字节一致、GUID保留；更新19实例绑定，当前仍仅2株位于独立原房间。蒲公英13个唯一标签最新通过，非同一轮全量验收。

`Audit-WindwardP06.py` 再核对123份旧蘑菇来源、10组媒体和144份未涉及保护文件，认可方案不变。报告见 [P06保护审计](evidence/p06-consumption-audit.json)。本轮编译后和结束时Console均未读到错误/警告。

仍需人工原画/镜头观感对照、其余17株与完整房间/关卡、载具碰撞及P01/P04承载/离台组合、S4完整复位链。多来源相反风的视觉朝向仍取有效重叠遍历结果，不宣称确定优先级。当前生命周期专项使用公开项目入口进行诊断，不能代替所有真实碰撞/受击/死亡组合。未做Windows构建或手柄验收，不据此签收S3。
