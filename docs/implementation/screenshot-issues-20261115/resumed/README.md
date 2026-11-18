> 后续状态：用户处理弹窗后已完成约定局部复测、帧耗时/Profiler 采样及现场清理，见[最终回执](../final/README.md)。下文保留当时观察及暂停状态，不能当作当前待办。

# MCP 恢复后的续验记录 · 2026-11-15

用户确认 MCP 恢复后，已重新选择 Windward 实例。最初确认：FrameworkScene，非 Play、非编译、非更新、场景干净；Trial.Active=false、Probe SessionState 为空、Console 零错误/警告。Editor MVID 仍是已验证的 281e0bd0-1438-4f0b-b1a7-499efeef9ead，没有新增 C#。

## B/C 实走

使用现有 PrologueC/Adjacent_Ready_Level，独立进度 a3d91f3c929d4ffca3b59a0da2f38b02。真实键盘输入完成 C→B、B→C、C→B，共 3 次 crossing：

- C→B：x64.5 →57.81998，y=-3.110014，Ground=true，无错误/门禁拒绝。
- B→C：x57.81998 →64.548，y=-3.109982，Ground=true，无错误/门禁拒绝。
- C→B 重复：x64.548 →59.419987，y=-3.110008，Ground=true，无错误/门禁拒绝。

原始输入保留在 evidence/passability-20261107/screenshot-issues-20261115/resumed/prologue-c/。相关联系人和坐标在本目录 *passed.json / c-to-b-repeat.json。首次在 ready 尚未落地时立即向左输入，曾停在 x62.51599，未跨房；随后往右走落下原关卡台阶，不能将这段误记为跨房通过。为返回检查点，显式调用公开 Health.Restore(0) 并等待真实恢复（它不是本轮自然伤害证明），恢复并站稳后完成上述三次真实跨房。该初次未站稳现象保留，仍需一轮全新启动先落地再跨房，以区分初次载入接触与修复后踏面的稳定表现。

## 短段帧耗时

在 Play 中安装临时 Application.onBeforeRender 回调，只在非暂停且新 frameCount 时记录 Time.unscaledDeltaTime，排除每次恢复运行后的前 2 帧。关闭 Probe 的周期文件采样，内存收集后在暂停时落盘；没有编辑生产 C#。测试临时 vSync=0、target=60。C 试玩结束前已解绑全部采样回调。

|短段|窗口帧数|中位 ms|P95 ms|P99 / 最大 ms|
|---|---:|---:|---:|---:|
|c-to-b|23|17.51|71.19|186.05|
|b-to-c|26|17.46|23.21|23.80|
|c-to-b-repeat|24|16.68|20.91|59.90|

窗口为跨房前最多 12 帧、跨房帧和之后最多 18 帧；暂停步进可能令尾部不足，不扩充/伪造样本。P99 在这样的小样本下接近最大值，不能推断长期百分位。首次 C→B 后新增 A 邻房驻留，后续往返为已驻留房间；首次进入 B 本身已经由 C 的一跳预载覆盖，不能将 186ms 称为 B 场景首次加载耗时。

结果说明：限帧设置已生效，但本编辑器短测仍存在 186ms / 60ms 长帧，不能声称切镜性能问题已修复。载入驻留刷新是待 Profiler 核对的候选，当前没有 CPU/GPU 归因证据，也不能将编辑器结果直接等同 Windows 构建表现。

## 再次启动受阻

停止 C 试玩后，确认已退出 Play，但 Trial.Active 仍在清理待恢复状态。在非 Play/非 changing 前提下调用现有 TryRestore，确认 Active=false、只剩 FrameworkScene；没有修改框架。

为 BrokenRoad 原定三组花格/平台诊断，通过 Unity Undo/序列化设置临时 allowIncompleteInterfaceReview=true，再发起现有 review Level 的 Position (14,-8.59)。启动请求超时返回空错误，只有 request.json；后续状态为 ping not answered。没有重复启动。框架 Start 在场景/依赖未保存时有原生保存确认，已立即请用户检查“保存试玩依赖”等弹窗。原因尚待用户确认，未将其直接当作普通断连消耗 10 次重连，也未自动关闭弹窗。

当前仍需：确认原启动结果、完成 BrokenRoad 三组实走/平台侧擦、A 原残片位置及 A→B、FirstStep→BrokenRoad 短切镜、全新 C 首次落地复核、对长帧获取定向 Profiler 证据、恢复临时 review 配置并确认最终场景/输入/独立环境清理。当前没有人工验收现场交付。

临时配置提醒：本次再次发起 BrokenRoad review 前，Trial.asset 的 allowIncompleteInterfaceReview 已通过 Unity 临时设为 true，当前启动结果未明，不在后台改写它；结束后必须恢复 backup/BrokenRoad-review-Trial.asset 对应的原值。该诊断设置不是生产玩法变更，不能随未清理现场误交付。桌面只读窗口库存仍未暴露 Windward，本轮没有桌面输入或自动关闭弹窗。
