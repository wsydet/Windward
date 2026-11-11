"""Publish the authorized cohort closeout from explicit receipts, preserving historical blocks."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

import json
from pathlib import Path

workspace=Path(__file__).resolve().parents[1]
evidence=workspace/'docs/implementation/evidence/stage2-all-theme-migration-20261030'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
final=read(evidence/'final-verification-r2.json')
summary=read(evidence/'runtime-summary-current.json')
counts=summary['counts']
assert sum(row['passed'] for row in counts.values())==92
assert all(row['failed']==row['pendingRevalidation']==row['awaitingCleanup']==0 for row in counts.values())
assert final['buildSucceeded'] and final['playerPassed']==3 and final['fontMemoryRestored'] and final['protectionPassed']
player_name=final['playerSummary']
protection_name=final['protectionReceipt']
links='evidence/stage2-all-theme-migration-20261030/'
status='32个独立内容候选已转换（序章4、森林18、山顶10），402个尺寸外围槽、32默认出生点、30组双向连接及192份试玩预设已接线。本组92项Editor用例已通过并正常清理；新Windows构建成功，三主题限定Player加载/保存继续/返回与退出通过，字体磁盘和内存、设置及既有修改保护核对完成。评级/X、未接边、章节转换及全内部路线仍未签收。'
for relative,link in [('docs/implementation/stage2-0243-acceptance-20261028.md','stage2-all-theme-migration-20261030.md'),('docs/design/implementation/README.md','../../implementation/stage2-all-theme-migration-20261030.md')]:
    path=workspace/relative;text=path.read_text(encoding='utf-8-sig')
    begin=text.index('<!-- ALL-THEME:BATCH:BEGIN -->');end=text.index('<!-- ALL-THEME:BATCH:END -->',begin)+len('<!-- ALL-THEME:BATCH:END -->')
    text=text[:begin]+'<!-- ALL-THEME:BATCH:BEGIN -->\n> 2026-10-31最新批量候选：'+status+'详见[实际覆盖与E/W](<'+link+'>)。\n<!-- ALL-THEME:BATCH:END -->'+text[end:]
    path.write_text(text,encoding='utf-8')

path=workspace/'docs/implementation/stage2-all-theme-migration-20261030.md'
text=path.read_text(encoding='utf-8-sig');marker='<!-- BATCH:CURRENT:END -->'
history=text.split(marker,1)[1].lstrip() if marker in text else text
rows='\n'.join('| '+label+' | '+str(counts[kind]['passed'])+' | '+coverage+' |' for kind,label,coverage in [
 ('Default','正式默认单关','32/32；按各自独立内容启动'),
 ('Connection','声明接口往返','30/30组、60方向；同一run/player、镜头与期望邻居集合逐项核对'),
 ('State','已实现挥旗三态','9/9；每主题锁定/可用/耗尽抽样'),
 ('Death','原危险区恢复与保存继续','12/12；山顶10、序章A修订点、森林补回危险区'),
 ('Wide','宽口高程','4/4；双向中部/上部，底部通行另在常规连接组'),
 ('Cloud','原云朵','2/2；实际承载、风响应及离开返回'),
 ('Cancel','准备取消与清理','3/3；每主题1项')])
current=f'''<!-- BATCH:CURRENT:BEGIN -->
# 三主题批量候选与集中验收：2026-10-31完成本组

{status}

| 主题 | 独立内容 | 外围槽 | 默认点 | 双向连接 |
| --- | ---: | ---: | ---: | ---: |
| 序章 | 4 | 48 | 4 | 3 |
| 森林 | 18 | 234 | 18 | 18 |
| 山顶 | 10 | 120 | 10 | 9 |
| 合计 | 32 | 402 | 32 | 30 |

新候选：`Assets/Game/Development/Windward/LevelAuthoring/AllThemes20261030`。旧候选与已通过证据保留。32是当前源镜头候选覆盖数，最终产品划分仍可调整。图固定100%、截图等比；四边尺寸槽、连续多槽开口、Scene预留提示与默认出生点已提供。402槽不等于402个已启用接口。

[源精确核对R3]({links}all-theme-source-proof-r3.json)覆盖334地图、51,456非空格、75完整危险区和668源根；无未声明地图/根/危险区差异。相较原51,468格，12格是此前10格接缝和本轮2格山顶返回空隙。山顶Very Close保留原AllThemes场景，新增ReturnSeamR2内容副本及Scene GUID，roomId不变；仅两格单向平台/生成支撑预留返回空隙，底口到达点X294→295，原默认检查点、锚点和Scheme保持。下穿槽位实际关闭并保持关闭，未借测试授予能力。详见[旧新映射]({links}summit-return-seam-r2.json)。

## 实际运行与清理

| 范围 | 通过项 | 实际覆盖 |
| --- | ---: | --- |
{rows}
| 合计 | 92 | 全部有正常清理回执，受规则/内容修订影响的用例已取得新结果 |

[逐项汇总]({links}runtime-summary-current.json)、[30组连接矩阵]({links}connection-status-current.md)、[非连接清单]({links}check-status-current.md)均从原始回执生成；保留{summary['preservedFailures']}份失败，不改写旧结果。原5项`c125`在Unity恢复后自行接续，没有重复Start；3通过/2失败后仅复验失败项。最终Wind→End上部在Y183.45845离地跨界、完整身体处于开口内，准确1次，原支撑面站稳；加载3/卸载1。同一run/player、最多1玩家、镜头偏差0、无死亡/恢复。详见[最终上部回执]({links}editor-batch-17ceeb4a29ce431ea4f17283ae842590/Wide-WindToEnd-Upper.json)。

最新主动MCP编译R16：Editor `72301632-f851-4a2e-ae77-216f34a665dc`、Runtime `52c81726-ae84-4875-bad9-90027b19151e`；本组完成及构建后均核对已加载程序集、无编译/导入/Play进行中。临时输入路由只用于观察器并在Finish恢复。山顶首接口真实步行卡边仍保留观察，常规跳跃往返通过不能写成步行平齐修复。竖向全身越界只在新AllThemes显式启用，旧102描述不变。输入修订、启动前超时、历史负例及限制见[运行观测](stage2-all-theme-interface-observations-20261030.md)。

## Windows与限定Player

[42场景构建清单R2]({links}build-plan-r2.json)使用独立验收Boot、3宿主与32内容；[MCP构建回执]({links}build-r2-result.json)为Succeeded，约114.73秒、277.25MB、0错误、2警告。两警告均为构建期间MCP WebSocket重连，见[BuildReport原文]({links}build-r2-report-messages.json)。原构建任务`build-67a47509e2`没有重提。

输出：`Builds/Windows64/Stage2-AllThemes-R2-20261030/Windward.exe`。这是独立开发验收包，没有静默切换正式路线或持久构建场景列表。

[三主题Player回执]({links}{player_name})：序章C、森林End of Forest、山顶Follow Cloud to Other Side均按明确白名单启动；各自使用全新隔离存储，完成加载、短输入、保存继续、返回菜单和退出，均最多1玩家、0死亡、无roomError，3项退出码均0。继续前后run与期望邻居集合保持，返回后玩家与当前小关清空。此为有限加载/继续验收，不代表三主题完整路线验收。隐藏Player产生的截图为全黑，已单独标为不可用的画面证据；功能结论来自运行轨迹，不将这些图片算作视觉通过。

本次未复现原生退出异常；历史异常独立保留，未扩大引擎调查。

## 最终还原与保护

[最终核对]({links}final-verification-r2.json)、[字体内存]({links}font-memory-final-r2.json)和[完整保护哈希]({links}{protection_name})：原有27,241文件按本轮前基线核对，旧候选/证据/正式三关无变化；项目20字体文件、包34字体文件均无变化，真实存储未变化，ProjectSettings恢复到本轮前原有修改。两TMP资源及所有子资源均不脏，0字符/0字形、单个1×1图集，原始像素SHA256为`6e340b9cffb37a989ca544e6bb780a2c78901d3fb33738768511a30617afa01d`。运行产生的字体字节另存后再精确还原，未使用Git重置或只清脏标记。

输入Editor行为恢复`PointersAndKeyboardsRespectGameViewFocus`，后台行为恢复`ResetAndDisableNonBackgroundDevices`，runInBackground=false、targetFrameRate=60。并行产生的`docs/implementation/README.md`能力规划交接入口保持原字节，不纳入本任务改写；没有提交、推送、升级、重部署或发布。

| 项 | 实际状态 |
| --- | --- |
| E05-R1 | 当前32候选源覆盖及精确归属通过；最终产品分关仍可调整 |
| E05-R2 | 本组32正式默认单关与30声明邻接往返、三态/恢复/宽口/云朵/取消通过；全内部路线未签收 |
| E05-R3 / W19 | 三主题独立内容、尺寸接口、默认点及邻接接线已实施、编译，并取得本组运行证据 |
| E05-R4 / W20 | 图、尺寸槽、多槽开口和制作提示已实现；评级刻度/逐关评级及X未完成 |
| W21 | 本组三主题集中运行、独立Windows及有限Player、字体/设置和保护核对完成；不等于阶段2整体签收 |

后续仍需处理未声明Platformless↔Wind边、章节转换与正式路线采纳，按需要完善全内部路线及山顶步行接缝，再集中确认难度刻度、逐关分级和样例X/A→X→B。不得将本组结果外推这些未覆盖范围。下方保留批量转换起点和计划的历史记录。
<!-- BATCH:CURRENT:END -->

'''
path.write_text(current+history,encoding='utf-8')
progress={'phase':'authorized-cohort-complete','editorCounts':counts,'editorPassed':92,'preservedFailures':summary['preservedFailures'],'build':'build-r2-result.json','player':player_name,'final':'final-verification-r2.json','remainingScope':'Unconnected edge, chapter/formal adoption, full interior routes, walking seam observation, rating/X; no stage2 overall signoff'}
(evidence/'runtime-progress.json').write_text(json.dumps(progress,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(progress,ensure_ascii=False))
