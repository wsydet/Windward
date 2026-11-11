# 2026-11-09 r44–r65 实际输入验证接续

同一 Play20、同 Run e0eb80d3608d45d69eb8e62eebe3c535；未重复启动、未导入历史存档。使用真实按键、原能力与事件门禁。保存/返回/进入或继续只用于独立复测准备，不计为关间步行证据。

| 范围 | 本轮结果 | 证据（forest-start-20） |
|---|---|---|
| FlyingMantis 右岸→Top/3 | 未通过，按用户“可以先记录，然后测试别的，我们最后统一处理”暂缓 | r44/r45；r45 提前短跳已实际登上载具，后续左跳失败 |
| 序章 C 内部长缺口 | 未通过；真实 W、F 被房间锁定；实际土狼时间 0.1 秒。已触及中柱并做出蹬墙，尚未稳定登顶 | PrologueC-r46 至 r49 |
| JumpMushroom 正式入口→MushroomForest Left/4 | 通过，实际跨越 Right/2 | JumpMushroom-r52-real-over-thorn-pillar.json；JumpMushroom-r52-Right2-MushroomForest-Left4.json |
| MushroomForest 下层→右侧检查点→上层长平台 | 通过真实 FW/原生蘑菇链 | MushroomForest-r56-* |
| MushroomForest 顶层平台 | 通过原墙面蹬墙登台 | MushroomForest-r60b-left-lip-wall-jump.json |
| MushroomForest Top/3→StandOnMantis Bottom/3 | 通过，并在 Stand 内稳定落地 (82.015,55.39) | MushroomForest-r61-*、r62b-*、r63-Top3-left-wall-follow.json |
| StandOnMantis Bottom/3→MushroomForest Top/3 | 通过原回落缺口，随后稳定落地回上平台 | StandOnMantis-r64-bottom-gap-return-Mushroom-Top3.json；MushroomForest-r65-return-safe-top-platform.json |

接口标号依据 Forest_Graph.asset Top/3↔Bottom/3；运行时碰撞对象仍有旧名 Port_Bottom_1，不能用对象旧名替代图端口身份。

Jump 原 Profile 入口 includeNeighbors=false，只能单房。新增隔离 JumpMushroomAdjacentReview20261109 Level/Trial，复用原默认出生、Profile、图、配置；仅启用相邻加载。先通过严格 Capture/Analyze，再创建资源，未启用 authoringReview / incomplete-interface 放行。未修改原正式路线。

Jump 中央柱危险触发器原为 3.25×7.75，与设计快照一致。站上柱顶会死亡；通过方法是蘑菇弹射后实际挥旗越过整段危险柱到右岸。未缩小危险区。
MushroomForest 现有 F 含按住 Space 的回弹尾段慢落；第二蘑菇上升更高后再挥旗，才能到第三蘑菇。没有改能力参数。r53–r55、r57–r59、r62b 的失败/限时记录全部保留，不标成独立成功；成功接续 r63 有实际跨房与稳定落地。
本轮未修产品代码，未改设计 JSON/已确认布局；67 个保护文件 SHA256 对比 changed=[]。未新发布网页。

最新状态：原 Play20 暂停，MushroomForest 上层平台约 (81.57,46.39)，健康100，非死亡/恢复中，跨房2次。真实 FW 与 forest.unlock.wall-tech.v1 保留。累计117死亡、11贴纸。SaveAsync→ReadAsync 已成功，当前 Run 导出 earned-after-mushroom-top3-roundtrip-20-r65.bin 与同名证据 JSON。current-state.json 为最新暂停状态；状态标题沿用旧候选名称，当前 LevelId 应以保存回读 JSON 为准。

仍未全验收：Flying 上层与 C 内部长缺口待统一处理；其余未验分支/反向接口、原 Legacy/正式整章与结局仍按既有清单继续。23/33 是实际输入覆盖，不代表33关全部通关。山顶隔离 FW 候选主线10房/9前向连接的历史通过不等于正式路线采用。
