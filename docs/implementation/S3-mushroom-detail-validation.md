# 普通方向蘑菇：旧尺寸、表现、刷新自有风与原路线

2026-10-20。当前 Ember0.20.4 / platformer-2d0.9.0，版本未改，保持完整认可方案 `WindwardWaveTrajectoryCandidate`。本轮真实补齐玩家分支的触发和表现，发现并修复暂停首帧动画推进；完整弹射尾段另发现 P06 契约缺口。**S3 仍未签收。**

## 实现

- 上／右／左三个既有原型保持原 GUID、Collider size=(1.4,0.5)、offset=(0,0.25)和0/−90/+90度旋转，新增 SpriteRenderer、原机制 Animator 及 `WindwardMushroomPresentation`。没有改玩家配置或导入旧玩家控制器。
- 定点迁移原蘑菇图片、19个Sprite身份、两个Clip、机制Animator和Mushroom1.wav。10份资产/meta字节均与只读来源一致；[来源哈希与目标清单](evidence/s3-mushroom-presentation-sources.json)留档。
- 旧 idle 7个Sprite键、0.7166666秒；On 13个Sprite键、0.8166667秒。完整引用通过Unity加载检查，保留 `Down@0`、`AudioMush@0`。[资产验证](evidence/s3-mushroom-presentation-assets.txt)。
- 声音用 Ember 的独立拥有者句柄，保持原0.5音量和重叠播放可能性，禁用/退出仅清理自己声音。CM3保持原Recoil、Uniform、channel1、0.2秒；上弹请求(0,0.5)，侧弹(±1,0)，世界方向不随根旋转二次变换。
- 自有风刷新复用已存在的成功弹射订阅，未重复加一套逻辑：原强风弱化、恢复挥旗资格；已弱风不重置寿命；无风或过期风不凭空生成。
- 新原房间白盒 `WindwardMushroomRoute.unity` 从森林 `forest/75565365` 的333个活动碰撞格生成75段连续行碰撞盒，保留蘑菇(36,27.75)，测试出生点(33.5,27)仅为局部测试入口。未把相机区域当安全区，未移动旧检查点。

## 运行与失败记录

| 运行 | 结果 | 范围 |
| --- | --- | --- |
| [094824 首轮](evidence/s3-mushroom-20261020-094824.txt) | 6通过、1失败 | 四个旧尺寸真实触发、自有风、原路线通过；暂停表现失败 |
| [095134 定位](evidence/s3-mushroom-20261020-095134.txt) | 1失败 | 音源已暂停，但Animator normalizedTime从0到0.0405026 |
| [095531 修复复测](evidence/s3-mushroom-20261020-095531.txt) | 5通过、0失败 | 四个受影响表现用例、暂停生命周期通过；增加实际音源和相机输出断言 |

最终7个唯一 `detail-*` 标签通过。此前首轮7个玩家入口标签保留原证据，不相加冒称完整机关验收。三次运行均完成输入设备/过滤器/后台设置清理，`CLEANUP COMPLETE=True`。

暂停修复在项目表现组件内：整体暂停时同步设置所拥有 Animator 的 speed=0，恢复为源速度1。避免 Time.timeScale 刚改为0而当前帧动画delta已缓存时继续推进。修复后120ms暂停中normalizedTime保持0，实际AudioSource.isPlaying=false；恢复后音源继续播放而不重发事件，禁用释放声音，重新启用不会补播旧事件，动画求值前禁用会取消待播声音。

旧尺寸四例目标120FPS，最终实际均值 **106.01 / 112.54 / 112.52 / 107.12 FPS**，固定步0.02秒。实际音源clip=Mushroom1、volume=0.5、isPlaying=true。CM3监听器最大绝对修正分别为(0,0.40)、(0,0.41)、(0.83,0)、(0.78,0)，符合上/侧轴向；请求左右符号另有断言。不把目标FPS当稳定实测。

刷新自有风用真实键盘造风后调用项目弹射入口验证：强风剩余寿命初始化1.5秒；过0.1秒为1.4秒，第二次弹射后仍1.4，未重置。拒绝请求不弱化；保持结束后实际按J再次挥旗成功并替换旧场；已过期场不复活。此边界用例明确是公开入口调用，不能混记为全部物理碰撞路径。

## 原路线的覆盖边界与新缺口

键盘从左台阶起跳，落入旧尺寸上蘑菇，向右控制，最终到达原台阶x42..44、顶面29.75；只触发一次蘑菇，没有用旗跳代替。完整运动追踪见[原始轨迹](evidence/short-edge/s3-mushroom-20261020-094824-mushroom-original-route.tsv)，[轨迹示意](evidence/s3-mushroom-original-route.svg)把玩家根轨迹叠在原碰撞格上。原数据与生成脚本见 `Migration/Mountain/s3-mushroom-original-route.json`、`Tools/Build-WindwardMushroomRoute.py`。

这是原房间**局部碰撞格白盒路线**，未接隐藏墙、检查点、贴纸和整房表现。完整轨迹复核还发现尾段减速度为29.43，旧规则高速度段应约120；该路线当前碰顶后落到目标，因此“可走通”不能替代“节奏还原”。四组无遮拦旧尺寸白盒同样复现尾段差异，详见 **[P06 弹射尾段交接单](S3-T03-launch-tail-gap.md)**。未改共享重力或轮询拼接私有运动来绕过。

## 保护、当前状态与下一步

19实例绑定目录已更新为带表现的原型映射，并按最终报告逐项标出通过范围和P06待办。[目录与证据审计](evidence/s3-mushroom-binding-audit.json)确认123份既有Mountain来源、111份认可配置/运行文件哈希一致；本轮新旧原型差异和旧绑定目录保存在 `.utmp/s3-mushroom-presentation-20261020`。

Unity完成编译及Play子集验证，最终Edit现场和Console另存[收尾证据](evidence/s3-mushroom-detail-final-editor.json)。未截图、未操作Mountain、未升级/重新初始化、未提交/推送。没有进行Windows构建。

后续门槛：

1. 通过维护流程交付P06尾段契约，再接线校准完整弹射轨迹，复验本局部路线及更多原解法。
2. 载具P01/P04继续等待；不提前接载具分支。
3. 蘑菇声音已验证实际播放，**新蘑菇听感尚未经人工确认**，不能套用此前S2挥旗听感确认；实机手柄暂缓。
4. 整关、其他风驱机关、S4复活/复位及S3总出口尚未完成。
