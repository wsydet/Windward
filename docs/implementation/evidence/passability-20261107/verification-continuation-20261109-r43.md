# 2026-11-09 接续补验 r21–r43

本轮没有补完全量可通关性/连通性。全程保持原Play20和同Run e0eb80d3608d45d69eb8e62eebe3c535，未重新Start、未导入历史归档。按真实房间白名单与既有实际解锁事件运行；没有产品C#修改，没有改设计JSON或已确认布局，没有新发布。

| 范围 | 实际结果与证据 |
| --- | --- |
| Flying 默认→右岸原检查点 | r27连续无死亡通过：小柱/塌落木台/安全岛→按真实载具高度发风/短跳登乘→Up蘑菇承载→正常起跳到(171.295,91.39)。见 forest-start-20/Flying-priority-r27-height-timed-board.json、Flying-priority-r27-rider-jump-right-bank.json。右岸检查点已正常激活。 |
| Flying 右岸→Top/3 | 未通过。直接跳、右侧蘑菇反向弹射及挥旗/墙跳衔接均有失败，原始r21-r34证据保留；不是不可达证明，不擅自改布局。此前Top3↔Lonely Bottom1局部往返仍通过。 |
| 序章 C Right/1↔D Left/1 | r36连续双向实际通行通过，健康100、crossings2、无死亡。见 PrologueC-D-local-roundtrip-verified-r36.json。独立D准备不代替C默认内部路线。 |
| 序章 D 上层 | r37原默认→左高阶→中央悬柱→右上远岸(140.349,3.89)→悬柱→原默认(106.365,-3.11)连续实走往返通过，健康100、无死亡。见 PrologueD-upper-full-loop-verified-r37.json。原装Legacy W/F锁定，无正式Profile或结局资格。下层贴纸13此前实收/保存继续通过。 |
| 序章 C 默认→中柱/出口 | 仍未通过。r35侧墙纵跳转换及r38/r39向外墙跳长按均失败并自然恢复；没有加F、改手感或改布局。 |
| Crossroad Right/3↔PlatformlessJump Left/0 | r41独立源端口准备后连续真实往返通过，两侧接地健康100。r40临时驱动目标ID占位符错误，误继续行走触险；已纠正驱动，失败保留，不记产品缺陷。 |
| Crossroad Left/6↔TravelWithMantis Right/3 | r42独立源端口准备后连续真实往返通过，两侧接地健康100、无死亡。见 Crossroad-Left6-Travel-Right3-forward-r42.json、Travel-Right3-Crossroad-Left6-return-r42.json。 |
| Stand Bottom/3↔Mushroom Top/3 | r43新独立入口被正式Capture拒绝：从FW中段分析完整19节点图时，Jump解锁事件路径未建立，前3房不可达。Trial草稿存在，Level未生成、未启动。见 StandBottom3Review-r43-preflight-rejected.json。未关闭Analyze或效果豁免，未删Mushroom对Jump的依赖，未补发事件。可后续从已有Jump正式入口实走进入Mushroom；避免重新创建已有草稿目录。 |

新增资产仅两套可用Level/Trial独立端口入口，以及一份未通过Capture的Trial草稿。保留原Room/Scene/Graph和正式路线；独立端口通过不等于房内默认点全路线通过。

保存回读为107次累计死亡（本轮新增18），11个唯一pickupId与11份bag一一对应，原FW/event保留。最新归档earned-after-forest-two-aux-ports-20-r43.json/.bin，2194字节，SHA256 1f61062c3ef52b530a056334e53d1dd25f841144a42033bda57ccdafc508e5eb；已确认归档存在和回暂停。

当前Play20暂停Crossroad Left/6内原检查点附近(214.52,142.39)，接地健康100；current-state.json为实际接续入口。临时驱动均释放按键。统计表修正BrokenRoad/JumpMushroom已有实际证据但runtimeInputTested误为false的问题，目前23/33源房有真实输入证据；这不是23房全功能通过。原山顶Legacy10房尚未正式采用/验证，隔离FW候选10房主线通过另列。

剩余：Flying右岸至Top3、C内部首/后长缺口、Mushroom Top3辅助连接及其他未覆盖反向/房内支路、原Legacy与正式章际/结局/整章保存续玩。不能宣称全项目验收结束。
