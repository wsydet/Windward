# 首轮覆盖盘点 · 2026-11-09 r229

当前仍为原 Play20、同 Run e0eb80d3608d45d69eb8e62eebe3c535，暂停于原装 SummitChapter 的 Top (385.117,93.640)，健康100、接地、速度0，无转场/死亡恢复中状态。没有重复启动或恢复旧归档。

## 覆盖与结果

- 33/33 来源房已有真实输入证据；这是测试覆盖数，不是通过数。原序章仍为 Legacy W 诊断，原山顶仍为 LegacyDiagnostic，不能代替正式 Profile 资格。
- 已声明三张测试图共33条连接、66个方向都有局部测试记录：65通过、1失败（JumpMushroom底口回落）。版本范围以 local-interface-direction-ledger-20261109-r155.json 为准；候选的反向证据不冒充原装正式路线验收。
- 原装山顶10房主线及9条前向连接本轮在同一 SummitChapter 中实走完成（r156–228）。Wall/FromWall/Jump失败后完整自然恢复，调整真实按键起跳/转换时机后通过，没有改物理或布局。原装结果见 original-summit-main-results-20261109-r229.json。
- MoveWithCloud 与 TwoCloud 第二朵云的启动、自然到期、碰撞关闭、失去支撑、自然死亡恢复和重新登乘已补验。TwoCloud追云失败输入原样保留。
- TravelWithMantis右入口经原生螳螂/蘑菇到左高台通过；左高台返回尝试失败，单列P04。Crossroad Left5↔Travel Right2局部双向通过。
- 原装 PrologueExitLocal→ForestChapter、ForestExitLocal→SummitChapter 真实出口转场完成，稳定抵达后保存/返回/继续通过；不是从序章A开始的连续全流程证明。森林转场期间驱动过早采样/续玩异常未抹除，之后稳定实际抵达与续玩成功。
- 11贴纸保存记录保留。本轮累计死亡118→126，均完成自然恢复；不得把刻意云到期测试或输入失败统一认定为产品缺陷。

## 暂存失败与限制

P01 FlyingMantis默认/右岸到Top3、P02序章C长缺口、P03 JumpMushroom底口反向、P04 Travel左高台返回本次走法失败，均保留待集中处理。FollowCloud云下直接再登乘仍是辅助路径历史失败/待复核。

新增P05已在原 SummitExitLocal（r153）和原 SummitChapter（r227）复现：真实终点 Accepted=1、路由匹配，但 EndingPending=false，完成记录为空。WindwardEnding.cs 的 CompleteRunAsync 只接受 LevelId="summit"，配置章入口却为 windward-closure-route-summitchapter / summitexitlocal，导致结局拒绝。按用户排序只记录，未修代码。

因此，首轮来源房输入与声明图局部方向已有完整覆盖清单，但全关通过、正式能力资格、全新游戏到结局验收尚未完成。不得将65/66局部接口通过解释为全部关内路线通过。

## 保存、保护及异常

r229最新存档2181字节，SHA256：8f57d66ab47179c198d7df3306db03ab7dba1dea08a3d76100a09c576a7e7884，已重新读文件核对。126死亡/11收集，同Run，未产生结局完成记录。归档仅备证，不恢复。

67个受保护来源文件（33场景、33Room及冻结设计JSON）指纹均与基线一致，见 protected-layout-after-r229.json。本轮未改产品C#、设计JSON、已确认布局或正式图；仅增加隔离Left5测试入口与测试文档/输入驱动。没有新增网页发布。

Console保留2条测试驱动时序异常：Exception: return failed；InvalidOperationException: 当前没有可编辑的 Windward 产品会话。不能报告Console零错误，亦不能据此认定产品转场失败。当前Play暂停且不在编译/导入中。

后续先依此清单统一处理失败项，再复测原失败路线及相关正反向、恢复和保存；本轮未提前开始修复。
