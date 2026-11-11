"""Update current cohort status from immutable raw receipts, outside Assets."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

import json
from pathlib import Path

if Path('docs/implementation/evidence/stage2-all-theme-migration-20261030/final-verification-r2.json').exists():
    import subprocess,sys
    subprocess.run([sys.executable,str(Path(__file__).with_name('Finalize-AllThemeProgress.py'))],check=True)
    raise SystemExit(0)

evidence=Path('docs/implementation/evidence/stage2-all-theme-migration-20261030')
batch=evidence/'editor-batch-a07f1b32467647b2956d01cefb055add'
results=[]
for path in batch.glob('Default-*.json'):
    value=json.loads(path.read_text(encoding='utf-8-sig'))
    if 'passed' in value: results.append((path,value))
passed=sum(value['passed'] for _,value in results)
clean=sum((batch/(value['id']+'-cleanup.json')).exists() for _,value in results)
summary_path=evidence/'runtime-summary-current.json'
summary=json.loads(summary_path.read_text(encoding='utf-8-sig')) if summary_path.exists() else {}
default_latest=[r for r in summary.get('latest',[]) if r['kind']=='Default']
if default_latest:
    passed=sum(r['passed'] for r in default_latest)
    clean=sum(r['cleaned'] for r in default_latest)
progress={'phase':'authorized-running','defaultResults':len(results),'defaultPassed':passed,'cleanupReceipts':clean,'defaultBatch':str(batch),'editorCounts':summary.get('counts',{}),'preservedFailures':summary.get('preservedFailures',0),'remainingScope':'Each connection/state/recovery/cloud/wide/cancellation/build/Player item requires its own receipt; never infer passes from default starts. Final restoration/protection remain separate.'}
block_path=evidence/'editor-block-current.json'
block=json.loads(block_path.read_text(encoding='utf-8-sig')) if block_path.exists() else {}
if block.get('status')=='waiting-for-target-editor':progress['phase']=block['status']
(evidence/'runtime-progress.json').write_text(json.dumps(progress,ensure_ascii=False,indent=2),encoding='utf-8')
counts=summary.get('counts',{})
other='；'.join(f'{kind} {v["passed"]}/{v["completed"]}（失败{v["failed"]}、规则变更待复验{v.get("pendingRevalidation",0)}、待清理{v["awaitingCleanup"]}）' for kind,v in counts.items() if kind!='Default') or '其他运行项目尚无完成回执'
status=f'32个独立内容候选已制作（序章4、森林18、山顶10），402尺寸外围槽、32默认出生点、30组双向连接、192份试玩预设已接线。源334地图/51,458单元格、75危险区、668源根核对通过；少于原51,468格的10格是此前已认可接缝，原始失败回执保留。用户已授权本组三主题集中验收，默认点正式启动当前{passed}/{len(results)}已运行项通过，{clean}份清理回执；{other}。连接、恢复、宽口高程、云朵和新构建/Player分别以实际回执为准，不能据默认启动签收。旧候选/证据保持，评级/X、未声明边、章节转换及全内部路线不在本组签收范围。'
if (evidence/'all-theme-source-proof-r3.json').exists():
    status=status.replace('51,458','51,456').replace('10格是此前已认可接缝','12格为此前10格接缝和本轮2格山顶返回空隙')
for path,link in [(Path('docs/implementation/stage2-0243-acceptance-20261028.md'),'stage2-all-theme-migration-20261030.md'),(Path('docs/design/implementation/README.md'),'../../implementation/stage2-all-theme-migration-20261030.md')]:
    text=path.read_text(encoding='utf-8-sig'); start=text.index('<!-- ALL-THEME:BATCH:BEGIN -->'); end=text.index('<!-- ALL-THEME:BATCH:END -->',start)+len('<!-- ALL-THEME:BATCH:END -->')
    text=text[:start]+'<!-- ALL-THEME:BATCH:BEGIN -->\n> 2026-10-30最新批量候选：'+status+'详见[实际覆盖与E/W](<'+link+'>)。\n<!-- ALL-THEME:BATCH:END -->'+text[end:]
    path.write_text(text,encoding='utf-8')
advanced=''
if (evidence/'compile-r4.json').exists():
    advanced='后续观察器MCP编译R4已确认Editor `41b384c9-e704-4b3d-876a-b96efb39d200` / Runtime `23505715-40ef-47e2-baf1-311bc19429e3`，Console无错误/警告。原连接首批两项玩家无输入超时，一项中断，三份清理完成；30原选择保留，待输入修订复验后继续，并非关卡通过或地形失败。见[观察器中断与修订](evidence/stage2-all-theme-migration-20261030/input-harness-interruption.json)。局部宽口/云朵6起点修订预检无错误，初始X145重叠失败保留。新42场景构建清单与白名单引导已准备，尚无本组Windows/Player通过回执。\n\n'
if (evidence/'compile-r6.json').exists():
    advanced='后续观察器已主动MCP编译R6并确认Editor `36586e20-b15e-463b-be93-cc7b9158f0cb`、Runtime `23505715-40ef-47e2-baf1-311bc19429e3`，Console无错误/警告。输入修订后真实接触记录定位山顶首连接地形边缘阻挡；R6普通跳往返已通过，步行卡边单列保留，不称作几何修复。32默认点通过保持，其他29连接批次进行中；见[接口运行观测与限制](stage2-all-theme-interface-observations-20261030.md)。6个局部起点修订预检无错误；新42场景构建清单和三主题白名单引导已准备，构建/Player仍待执行。\n\n'
if (evidence/'compile-r8.json').exists():
    advanced='最新MCP编译R8确认Editor `a578959c-3bd2-4bbd-9761-d1106843770d` / Runtime `52c81726-ae84-4875-bad9-90027b19151e`，Console无错误/警告。首轮30连接25通过/5失败且全部清理；新AllThemes已显式启用竖向全身越界，旧102描述未启用，水平/宽口中心判定保持；6宿主/64房间预检无错误。7受影响竖向连接及Falling返回落脚正在复验，旧规则结果保留为历史证据并标待复验。见[新规则迁移](evidence/stage2-all-theme-migration-20261030/vertical-whole-body-migration.json)、[实际连接矩阵](evidence/stage2-all-theme-migration-20261030/connection-status-current.md)。32默认点通过保持；后续三态/恢复/云朵/宽口高程/取消/构建/Player/最终还原仍分别等待实际回执。\n\n'
path=Path('docs/implementation/stage2-all-theme-migration-20261030.md')
if (evidence/'compile-r9.json').exists():
    latest_compile=json.loads((evidence/'compile-r9.json').read_text(encoding='utf-8-sig'))
    advanced=f'最新MCP编译R9确认Editor `{latest_compile["editor"]}` / Runtime `{latest_compile["runtime"]}`，编译/导入结束，随后Console无错误/警告。32默认点通过保持；连接最新结果为{counts.get("Connection",{}).get("passed",0)}/30组，逐项以原始回执和正常清理为准。新AllThemes显式竖向全身越界，旧102描述未启用，水平/宽口规则保持。R9仅延长教学段墙跳并推迟山顶挥旗时机，未改变地形或玩家。其余状态/恢复/云朵/宽口/取消/构建/Player和最终还原各自等待实际回执。见[接口运行观测](stage2-all-theme-interface-observations-20261030.md)及[当前连接矩阵](evidence/stage2-all-theme-migration-20261030/connection-status-current.md)。\n\n'
original=path.read_text(encoding='utf-8-sig')
if (evidence/'compile-r10.json').exists():
    latest_compile=json.loads((evidence/'compile-r10.json').read_text(encoding='utf-8-sig'))
    advanced=f'最新MCP编译R10确认Editor `{latest_compile["editor"]}` / Runtime `{latest_compile["runtime"]}`，编译/导入结束，Console错误0；仅有一条MCP WebSocket重连警告，未扩大连接调查。R10只修正真实输入和云朵观察器成功清理后的提前返回，运行时程序集未变。首轮其余32项24通过/8失败且全部清理；8失败项已启动增量复验，不重跑已通过默认点/三态/取消。当前逐项结果以[连接矩阵](evidence/stage2-all-theme-migration-20261030/connection-status-current.md)、[非连接清单](evidence/stage2-all-theme-migration-20261030/check-status-current.md)及原始回执为准。见[实际输入问题与修订](stage2-all-theme-interface-observations-20261030.md)。新构建/Player及最终还原仍待各自回执。\n\n'
marker='<!-- BATCH:CURRENT:END -->'
for revision in [11,12,13,14,15,16]:
    proof=evidence/f'compile-r{revision}.json'
    if proof.exists():
        latest_compile=json.loads(proof.read_text(encoding='utf-8-sig'))
        advanced=f'最新已确认MCP编译R{revision}：Editor `{latest_compile["editor"]}` / Runtime `{latest_compile["runtime"]}`，编译/导入结束，后续Console无编译错误。Very Close改为新ReturnSeamR2内容副本，旧场景保留；两格单向平台预留返回空隙，底口到达点(294,72.66)→(295,72.66)，锚点/默认检查点/Scheme不动。下穿能力槽位实际关闭并保持关闭，前述误读已在观察记录纠正。[新源核对R3](evidence/stage2-all-theme-migration-20261030/all-theme-source-proof-r3.json)334地图/51,456格/75危险区/668源根无未声明差异；差异为旧10格与本轮2格接缝。Very Close新预览含实际空隙与主题背景。山顶4点及修订宽口起点X281的[预检R5](evidence/stage2-all-theme-migration-20261030/preflight-r5.json)无错误；R4的X282.25实体重叠失败保留。受影响默认点、S7/S8和Very恢复必须取得新回执，当前状态见[连接矩阵](evidence/stage2-all-theme-migration-20261030/connection-status-current.md)、[逐项清单](evidence/stage2-all-theme-migration-20261030/check-status-current.md)和[修订依据](stage2-all-theme-interface-observations-20261030.md)。新构建/Player和最终还原尚待独立回执。\n\n'
if marker in original: original=original.split(marker,1)[1].lstrip()
if block.get('status')=='waiting-for-target-editor':
    advanced+='当前等待目标Unity现场确认：R12编译与Console已确认，随后5项复验启动返回空结果，原批次`editor-batch-c1252180d22c42c2a4dd40319ffd9801`及首请求存在，但尚无首项运行回执；只读MCP状态也未返回。已请用户检查弹窗/导入和目标实例，未重复启动。只读窗口清单未能唯一定位Windward，未操作其他实例或确认弹窗。见[原请求与恢复入口](evidence/stage2-all-theme-migration-20261030/editor-block-current.json)。构建/Player及字体磁盘和内存最终还原仍未执行，须先确认原试玩结束及清理。\n\n'
current=f'''<!-- BATCH:CURRENT:BEGIN -->
# 三主题批量候选与集中验收：当前执行状态

{status}

| 主题 | 独立内容 | 外围槽 | 默认点 | 双向连接 |
| --- | ---: | ---: | ---: | ---: |
| 序章 | 4 | 48 | 4 | 3 |
| 森林 | 18 | 234 | 18 | 18 |
| 山顶 | 10 | 120 | 10 | 9 |
| 合计 | 32 | 402 | 32 | 30 |

新候选位于 `Assets/Game/Development/Windward/LevelAuthoring/AllThemes20261030`。旧22份内容复制后保留roomId，新Scene GUID独立；山顶10份从原源根逐项明确归属转换，非十份整关副本。32为当前源镜头候选身份覆盖数，不预锁最终产品小关数。

制作与短Edit证据：

- [源精确核对R2](evidence/stage2-all-theme-migration-20261030/all-theme-source-proof-r2.json)：334地图/75完整危险区/668源根恰好一次，Grid/Anchor/Prefab及地图世界变换保持。森林补回8原装饰和1完整危险区；唯一宿主共享边缘地图恢复原10,235格。R1错误原样保留，5处已认可两格接缝保持。
- [规范化完成](evidence/stage2-all-theme-migration-20261030/normalization-complete.json)与32份birth回执：默认点、入口到达和检查点恢复独立。10处恢复点微调（序章A1、山顶9），原检查点触发不动；逐项旧新位置落盘。
- [预检](evidence/stage2-all-theme-migration-20261030/preflight-r1.json)：6份正式宿主/默认入口检查、64份Single/Adjacent房间制作检查无错误；192份三态预设冻结捕获完成。Edit预检不是Play通过。
- 三份ui-geometry回执验证402槽的四边分布和线端圆心误差小于0.001px；图固定100%、截图等比。32份preview-r2回执包含正式主题背景及共享静态边缘图，R1图片和失败保留。
- [集中矩阵R2](evidence/stage2-all-theme-migration-20261030/centralized-connection-matrix-r2.json)：92个默认/入口选择、40检查点。Platformless↔Wind及章节转换仍未接通/未采纳。

编译：新增批处理、规范化、共享静态预览及集中观察器已主动MCP请求编译，Play前确认新Editor MVID `eea859c0-2af5-4c53-bd33-df38c52f0884` / Runtime MVID `4f0e9af9-61a3-40bc-8390-68a701c380f4` 已加载、编译/更新结束、Console无错误。运行批次中不修改导入C#。

{advanced}用户回复“授权这组三主题集中验收”，[授权原文与边界](evidence/stage2-all-theme-migration-20261030/centralized-run-authorization.json)保留。32默认点批次只提交一次，当前[进度](evidence/stage2-all-theme-migration-20261030/runtime-progress.json)、[逐项汇总](evidence/stage2-all-theme-migration-20261030/runtime-summary-current.json)及原始editor-batch回执为准。编译/Play域重载期间连接暂不可用，用户确认“在编译，没有窗口”；不重复启动原请求。正式Play初始化及域重载每项约85—95秒，集中范围未扩大，实际总耗时将超过最初60—90分钟估计。

| 项 | 实际状态 |
| --- | --- |
| E05-R1 | 当前32候选的334地图/75危险区/668源根精确归属核对通过；最终产品划分仍可调整 |
| E05-R2 | 旧样板证据保留；本组默认点已运行{len(results)}项，通过{passed}项；不能代替相邻通行/宽口验收 |
| E05-R3 / W19 | 32独立内容及存量尺寸接口/默认点统一已实施、编译、短Edit预检；集中运行进行中 |
| E05-R4 / W20 | 固定比例四边尺寸槽/多槽开口/单关入口已实施；评级刻度、逐关评级及X未完成 |
| W21 | 集中验收进行中；新Windows/Player、最终字体/设置和保护核对未完成；阶段2不整体签收 |

下方保留本轮开始时的22/32覆盖与批量计划，仅表示历史起点。
<!-- BATCH:CURRENT:END -->

'''
path.write_text(current+original,encoding='utf-8')
print(json.dumps(progress,ensure_ascii=False))
