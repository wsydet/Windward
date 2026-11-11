# Crossroad 周边专用配对实施与验证（2026-11-10）

本轮执行用户确认的 B 原位方案，并采用本轮追加的 E 特殊位置配对：Travel、Crossroad、Between 的指定侧口净高均为 7，仅允许登记的双端互相连接。Falling 与 Between 恢复 1×1，保留原房间身份、关内相对布局及原连接关系。Crossroad 保持 1×3，不扩房、不增加长阶梯。

## 实际落盘

| 房间 | 保存房框 X / Y / W / H | 内容刚性位移 | 接口处理 |
|---|---|---|---|
| TravelWithMantis | 170.5 / 135.5 / 42 / 24 | 0 / −1 | A/B 门口相对房体上接 1，世界口位保留；两口专用配对 |
| FallingMantis | 170.5 / 159.5 / 42 / 24 | +42 / 0 | Right/3 → Right/0，直接对接 Crossroad Left/2 |
| BetweenWallDandelion | 254.5 / 125.5 / 42 / 24 | 0 / +4 | E 保留归位后原入口中心 135，净高由 4 扩至 7，位置专用 |
| Crossroad | 212.5 / 125.5 / 42 / 72 | 0 / 0 | A/B/E 指定双端配对，其他连接身份保留 |

实际接口：

- A：Travel `travel-upper` ↔ Crossroad `Left/5`；X212.5，Y151.5–158.5。
- B：Travel `travel-lower` ↔ Crossroad `Left/6`；X212.5，Y141.5–148.5，原位未下移。
- C：Falling `Right/0` ↔ Crossroad `Left/2`；X212.5，Y175.5–182.5。
- E：Crossroad `Right/8` ↔ Between `Left/2`；X254.5，Y131.5–138.5。此前 E 固定槽 Y127.5–134.5 的候选已被本轮追加确认取代。

`FallingMantisApproach` 仅退出活动图，原资产保留。主森林图由 19 节点 / 21 边恢复为 18 原房 / 20 边；FW 分支图、Travel 诊断图及旧能力迁移图中的相关引用同步。旧能力迁移图原本存在 `Sequence contains no matching element`，本轮仍保留该基线错误，不宣称该旧图验证通过。

Between 底部坠落伤害区保持稳定身份 `forest/1837064306/danger-9159914072777334422`，保存范围 X262.5–294、Y125.5–126.5，即房框内部最下面一格。其他三个陷阱只随房体整体 +4，不改变伤害配置。原 r3 底部补实保留；清除错误双屏外扩边界，不裁除保留的原补实内容。

## 规则与场景处理

专用口显式保存当前几何版本、配对组、对侧 RoomId 和 PortKey。双方须同组互指、接缝与实际范围一致；实际占用不允许重叠或拆分连续口。普通接口编辑器阻止静默丢弃此信息。蓝图端口、占用带、标签均使用真实专用位置，显示“专用7格”，拼接校验仍拒绝错组或错口。

跨口净空预检仅认可冻结运行图中互相登记的对侧合法薄踏面；真实墙体、危险区、没有 Effector 的假踏面仍会拒绝。`rule-checks.json` 保存 1 项正向及 7 项负向检查；`physical-pair-rule-checks.json` 保存实体墙即使带对侧标记也不能豁免的检查。

四房实际使用优化后的 `__BatchSolidGeometry_20261107` 碰撞表示。最终保留该表示，只裁受影响门口和错误扩展边界，同步原 Tilemap 数据，不叠加启用停用的原碰撞/旧踏板。A/B/E 使用有归属、有可见图的局部单向薄踏面；Travel 下口踏面避开原默认点/检查点。Crossroad 底口的优化单向平台补充原支撑登记，防止预检把合法原平台当作新障碍；Right/3 原到达点在不改地形的情况下校正至现有地面 (252,167.41)。该到达点静态核对通过，扩大邻接组的启动仍受下述旧项阻挡，不能算实际 D 往返通过。

每次场景施工从本轮冻结备份开始，失败草稿已回退且保留 superseded 记录。最终保存位置与统一变换量逐根核对，未在已移动的版本上重复叠加位移。Travel 外置上口保持原世界锚点；Between 底部伤害区按用户指定最低行额外调整，均在重开核对中列为明确例外。

## 编译、保存与保护核对

- 初始通过 MCP 核对为 Edit、无暂停/活动 Trial、FrameworkScene 无未保存修改；未恢复旧存档。
- 规则修改后主动请求 Unity 编译，等待域重载、新代码加载及 Console，再开始 Play。最新编辑器模块 MVID 为 `645273d4-a19b-4478-83bc-bab280083d02`；编译错误 0。原运行规则模块新 MVID 为 `4182859d-5d3f-4a56-89ab-8da974d5dffb`，编辑器净空配对修正中间 MVID 为 `8581ca35-fe2e-411d-aef5-f657308ac20c`。
- 四场景由 Unity API 保存、关闭、重新打开检查。默认点、启用接口的落脚/净空/Portal、房框及相机策略核对通过，见 `reopened-final.json`。
- 67 文件冻结清单中，仅授权的 4 个 RoomDefinition、4 个内容场景和主森林 Graph 改动；其余 58 项字节指纹一致。设计 JSON 未写入。
- Tilemap 保留格子的素材、Sprite、矩阵、颜色、标志逐格语义一致。Falling 未删原 Tilemap 格子；Travel 62（含下述48个框外旧边尾段）、Crossroad 40、Between 600 个删除记录只涉及两层对应门口/错误扩展边界，并有逐项施工记录。未修改保留格子的布局或素材。
- 四房工作台缩略图由当前保存场景重新捕获；预览没有保存回源场景，源场景指纹复核保持。当前实际连接蓝图：`index.html` / `connection-blueprint.svg` / `connection-blueprint.json`。三个有效相关图的全部世界/图示接缝差为零或浮点容差内。

## 真实 FW 实走结果

采用现有 FW 分支图、严格 Profile 预检、独立测试存储和正式 Main/切房管线。真实输入仅 A/D/Space，无瞬移、补能力、改生命、伪造拾取或事件。实测允许集合为墙跳/滑墙/挥旗，初始挥旗 1 次，事件为空；这些测试不冒称从序章取得 FW 的全流程验证。

| 验证项 | 结果 | 证据 |
|---|---|---|
| A Travel 上口 ↔ Crossroad | 双向通过，crossings=2，生命100 | `play-A/roundtrip.json` |
| B Travel 下口 ↔ Crossroad | 双向通过，crossings=2，生命100 | `play-B/roundtrip.json` |
| C Falling ↔ Crossroad 直连 | 双向通过，crossings=2；从原检查点区域跳回门口再出关，crossings=3 | `play-C/roundtrip.json`、`checkpoint-to-exit.json` |
| E Between ↔ Crossroad 专用口 | 双向通过，crossings=2，生命100 | `play-E/roundtrip.json` |
| Travel 1×1 镜头 | 返回房内继续移动后固定于 X191.5 / Y147.6875 | `play-A/interior-camera.json`、`play-B/settled-camera.json` |
| Falling 1×1 镜头 | 门口至检查点区域移动，固定于 X191.5 / Y171.6875 | `play-C/interior-camera.json` |
| Between 1×1 镜头 | E 口进入后向右移动，固定于 X275.5 / Y137.6875 | `play-E/interior-camera.json` |
| Crossroad 长房下限 | E 下层镜头 X233.5 / Y137.3125，半高11.8125，视口下缘=房框Y125.5 | `play-E/cross-bottom-camera.json` |
| Between 最低行坠落伤害 | 正常走出检查点后落入底部，生命0；自动回原检查点、生命100、接地、recoveries=1 | `play-E-bottom/fall.json`、`recovered-final.json` |
| 关闭预览后 Travel 默认点试玩 | 通过：默认检查点跳出 B 后往返，crossings=2、生命100、地形可见、载具在 WW_WorldObjects、固定镜头正常 | `play-Travel-after-preview-r2/default-to-B.json`、`final.json` |

E 首次补验底部途中触发编译守卫清理，随后 Probe 在编辑态超时；保留 `play-E/failure.txt` 和 Console 归档。该次中断不记为底部通过；底部结果采用后续独立 `play-E-bottom` 的实际死亡/完整恢复。没有修改框架包或绕过守卫。

## 仍须区分的未完成项

本轮 A/B/C/E 共 8 个方向通过，不等于整个 Crossroad 邻接组或 33 房全部通过。扩大到 Crossroad 当前房及全部一跳邻居时，严格预检仍发现未改动资源的旧项（文件指纹与本轮前一致）：

- WindAboveMantis：旧的额外出口触发器及 Left/2 到达点重叠。
- Rest：Top/3 到达点与合并实体重叠，Top/3 与 Bottom/0 的优化单向平台未在原支撑中完整登记。
- PlatformlessJump：默认点缺支撑，Left/2 到达点与合并实体重叠。

详见 `expanded-cross-neighbor-preflight-blockers.json`。CrossD 扩大邻接组启动因此被正式预检拒绝，未绕过，也未将这些房间改布局。其他既有整关待验（Flying 上层用户判定不可通过、JumpMushroom 留用户测试、Travel 完整挑战路线等）沿用历史记录，不因本轮局部门口通过而关闭。未宣称整图正式连续通关或线上新版发布成功。

## 回退与接续

本轮源备份：`.utmp/special-pair-implementation-20261110/before/`；场景施工脚本和审计脚本同目录。回退需成对恢复 RoomDefinition、Scene、相关 Graph 及本轮规则，不可只恢复单端或再次应用位移。后续继续先核对 Play/Trial/清理状态，使用已经保存的 SpecialPair20261110 预设，不恢复历史槽位。制作回执以实际完成阶段追加，不代替人工验收或全图发布资格。


## 最终收尾核对

Travel 关闭预览后的首个启动请求停在依赖保存确认，未形成可玩轮次，Probe 超时；核对 Edit/无活动 Trial、依赖已保存后才启动 r2。r2 从真实默认检查点以 D+Space 跳入 B，返回并落地，生命100、crossings=2；19个地形显示层启用（唯一停用者为隐藏碰撞图层），载具显示层 WW_WorldObjects/order0 保持。截图 Travel-runtime-after-preview.png。该补验不替代 Travel 全挑战路线。

最终巡检还清除了 Travel 右边界错误旧48格保护边在单屏框外的两个尾段（X211.5–212.5，Y124.5–135.5及159.5–172.5）：两层共48个框外格子、两个合并碰撞矩形，房框内内容与 A/B 接口不变。上尾段原本进入恢复后的 Falling 房框，不能作为保留原布局的原生玩法。证据 travel-obsolete-exterior-tail-cleanup.json。Falling 原合并碰撞无框外残留。

另对全部12个启用 Portal 逐一按轴核对：左右口使用 Y 范围，顶底口使用 X 范围，保留 Crossroad Bottom/3 原 X239.5–243.5；最终保存重开检查失败0，见 final-portal-axis-and-save-check.json。当前蓝图 JSON 的范围字段也明确记录轴，不把水平口错误写成 Y 区间。


结束状态：FrameworkScene、Edit、无暂停/活动Trial/玩家/未保存场景；清理编译/启动中断遗留的本次虚拟输入设备后，Probe设备0，仅保留原生Keyboard。见 final-editor-state.json、input-cleanup.json。Console历史启动保存确认/Probe超时完整归档至 console-final-archived.json，不将这些测试中断误记为编译错误，也不宣称整轮无中断。未提交Git或发布线上新版。
