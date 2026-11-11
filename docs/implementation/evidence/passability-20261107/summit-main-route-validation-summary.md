# 山顶隔离 FW 主线验收汇总

## 2026-11-08 最终更新：山顶隔离 FW 主线完成

FollowCloud 及后五房已按实际 FW 能力、forest.unlock.wall-tech.v1 事件门禁完成真实按键通行。结合此前四房证据，山顶隔离候选累计 10 房主线及 9 条前向连接通过。详见 [逐关结果](summit-fw-candidate-results.json) 与 [最终暂停和保存核验](summit-final-pause-and-save-verified.json)。

FollowCloud 使用原定向蘑菇，等待发射门禁解除后重新按 F，再墙跳越柱；JumpToOtherSide 经原塌落平台、足够高度的竖向墙跳及 F 越刺；FollowCloudToOtherSide 实际启动、乘坐及再次落回移动云，越过两根刺柱；NearTop 经原平台、上部竖井，从 Top/4 到 VeryClose Bottom/0 稳定落地；VeryClose 完成两处间隙、右阶梯及 Right/0→Top Left/1；Top 经原山顶阶梯到达原出口，在触发区内稳定接地，健康 100。

本轮无需修改项目 C# 或场景。10 个原 Room 与来源 Scene 的 SHA256 均与候选建立时一致；原 Legacy Profile 及正式路线保留，候选和原图 9 条连线一致。Console 核验无错误。未重复启动、未恢复旧档；Top 首次越过出口后，仅用本轮新保存的当前检查点经正式 Save→Return→Continue 在同一 Play/Run 重试，保留全部失败记录。NearTop 初次策略把到达高度误设为 >78，原配置实际为 77.66；保留该失败日志，以实际接地、碰撞支撑及跨房记录独立核验通过。

最终仍为 Play 15，暂停于 Top (385.7854, 93.6399841)，接地、速度零、健康 100。RunId e0eb80d3608d45d69eb8e62eebe3c535；正式 Save/Read 回读累计死亡 61、六枚贴纸各一枚，能力和事件保留，存档 SHA256 c84fa517117ca86ead7499cfc768dd18bbc8d4c48df6a077988f4812f871a41e。候选本次 Play 合计自然死亡恢复 21 次，其中本轮新增 7 次。

验收范围为隔离 FW 主线和前向连接。FollowCloud 柱下直接重新乘云辅助路线、全部反向/辅助路线未宣布通过。Top 原出口物理到达已通过，但候选未绑定正式章节路线，canonicalEndingAccepted=0；正式结局、Legacy 迁移和候选线上发布均未执行。本轮没有新增妙搭发布。编辑态正式生产回执留待下一次必要退出 Play 时更新，不为回执单独结束当前暂停会话。

