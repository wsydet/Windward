"""Update only this authorized group's current status, preserving historic receipts."""
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
evidence = root / 'docs/implementation/evidence/stage2-forest-ridge-20261029'
summary = json.loads((evidence / 'runtime-summary.json').read_text(encoding='utf-8-sig'))
selected = summary['selected']
count = len(selected)
pending = [name for name in summary['expected'] if name not in selected]
samples = sum(row['frames'] for row in selected.values())
carrier_closed = 'Carrier-F' in selected
native_current = any(row['passed'] and row.get('currentCandidate') for row in summary['native'])
native_text = ('接缝修订后的R3 Windows构建及隔离Player邻接加载、死亡恢复、保存继续/Menu清理与退出0已通过。' if native_current else
               'R2 Windows/Player限定通过保留；该构建在接缝修订前，当前候选仍需新构建及Player验证。')
current = (f'已获授权并实际执行：Sticker behind / Flying Mantis的新八节点候选当前选定Editor回执通过{count}/32项、{samples}采样；'
           '12种入口状态、两处往返、四检查点原危险区死亡恢复/保存继续、三平台完整周期、五个原蘑菇、贴纸去重/保存继续及准备取消已有通过回执。'
           'Flying左入口因原地面挥旗反冲由(133,88.66)内移至(135.5,88.66)，锚点/地形/检查点不变，三态复验通过。'
           'Sticker实际返回被原单向支撑阻挡后，仅新候选清除(-17,-9)/(-16,-9)两Tile并停用对应源根，形成世界x[94,96]回落口；底口出生x97.5→100.5保留原挥旗反冲余量，检查点不动，三态与上下往返复验通过。'
           + native_text + '隐藏截图黑帧不作视觉证据。Editor修改经MCP主动编译并确认新程序集加载，Console历史警告/失败保留。'
           + ('三条正式入口完整主路线保持通过；Carrier-F辅助尾项已用原下层净空路线连续两次实际通过，无死亡/恢复，旧失败保留。' if carrier_closed else '三条正式入口完整主路线均已通过，共555采样、健康100、死亡恢复0；独立Carrier-F辅助输入脚本仍失败，螳螂功能由Flying完整路线覆盖，不把辅助失败改写为通过。') +
           '原失败/旧候选/旧证据保留，不扩大为整体签收。')
targets = [
    ('docs/implementation/stage2-0243-acceptance-20261028.md', 'stage2-forest-ridge-20261029.md'),
    ('docs/design/implementation/README.md', '../../implementation/stage2-forest-ridge-20261029.md'),
]
marker = '> 当前两新森林验收（2026-10-29）：'
for path, link in targets:
    file = root / path
    text = file.read_text(encoding='utf-8-sig')
    line = marker + current + f' 详见[实际结果与E/W边界]({link})。E05-R1/R3仍部分，R4评级/X与W19—W21整体未完成，阶段3不启动。'
    lines = text.splitlines()
    if any(x.startswith(marker) for x in lines):
        lines = [line if x.startswith(marker) else x for x in lines]
    else:
        lines[2:2] = [line, '']
    file.write_text('\n'.join(lines) + '\n', encoding='utf-8')

file = root / 'docs/implementation/stage2-forest-ridge-20261029.md'
text = file.read_text(encoding='utf-8-sig')
lines = text.splitlines()
lines[2] = '> ' + current + ' 下方制作轮记录保留历史时点，以文末本组运行接续和最新汇总为准。'
text = '\n'.join(lines)
start = '## 本组授权后的运行接续'
body = ('\n\n' + start + '\n\n' + current + '\n\n'
        + ('尚无选定通过回执：`' + '`、`'.join(pending) + '`。未通过项保留原始失败，不能以局部机关触发替代完整路线。' if pending else '本组32项均有选定通过及健康清理回执；只覆盖当前两新关、Bounce新上口与声明的既有邻居。') + '\n\n'
        + '四检查点此前保存继续观察器失败，现已修正观察器代次/键盘释放边界并实际复验；最初Death-K0输入越过原危险区，改为在原下层坑内落下后实际死亡恢复通过。原始观察器、输入和接线负例均保留。螳螂局部试验与正式左入口完整路线分开记录，不扩展载具查询范围、不改原机关参数。\n\n'
        + '[三条完整路线](evidence/stage2-forest-ridge-20261029/main-routes-summary.json)分别为Sticker单关7.58秒、Sticker继续邻接Flying6.96秒、Flying单关9.58秒，共555采样；每条同一玩家/run、健康100/死亡恢复0、最多1玩家、BGM一次/镜头归属偏差0。Flying实际登乘、41个受风采样、受风样本x148.7161—159.100311及原载具4次弹射有原始证据。独立Carrier-F先前失败保留于[旧开放问题](evidence/stage2-forest-ridge-20261029/carrier-coverage-and-open-observer.json)；后续改为提前转入原下层净空、未到位置超时即失败，已[连续两次通过](evidence/stage2-forest-ridge-observer-20261029/carrier-two-consecutive-passes.json)，分别7.77/7.84秒，实际登乘/受风、健康100、死亡恢复0、镜头偏差0且清理健康。仅Editor观察器与独立输入计划变化，运行源码/场景/配置不动，R3构建及Player证据继续适用。\n\n'
        + '最新Editor输入驱动经MCP显式编译，已加载MVID `d5a89338-03df-4a7d-902c-92101a6b3305`，非编译/更新且scriptCompilationFailed=false，随后读取Console并保留六条既有包空Editor asmdef诊断与MCP警告；业务编译成功，新读取0错误/警告再Play，见[最新编译](evidence/stage2-forest-ridge-observer-20261029/compiled-r10.json)。中途HTTP服务断连及弹窗均保留过程，用户处理后先查询原操作/同实例，未重复启动。R7废弃字段CS0414已删除并重新编译；此前包内空Editor asmdef诊断与最初错误短构建场景表保留，不据最终Console空抹去历史。\n\n'
        + '[运行汇总](evidence/stage2-forest-ridge-20261029/runtime-summary.json)仅选择通过且正式清理健康的用例，并排除接缝修订前已失效的底口三态；[两格接缝旧新映射](evidence/stage2-forest-ridge-20261029/return-seam-r6.json)、[出生余量](evidence/stage2-forest-ridge-20261029/bottom-spawn-r6.json)、[修订后的50源根/20地图对照](evidence/stage2-forest-ridge-20261029/normalized-content-proof-r6.json)及[24入口预检](evidence/stage2-forest-ridge-20261029/preflight-r6.json)保留范围依据。\n\n'
        + '当前接缝版本的[R3 Windows构建](evidence/stage2-forest-ridge-20261029/build-r3.json)为64.01秒、275.22MB、0错误/警告，使用显式16场景清单，未更改正式场景登记；[隔离Player回执](evidence/stage2-forest-ridge-20261029/player-3635992e4ff347a5af511e8266799189/summary.json)通过内容3→2、最多1玩家、原危险区死亡1次/完整恢复站稳、同run保存继续/继续输入、Menu玩家0及退出0。隐藏截屏仍为黑帧，不据此声称图像通过；[新的编辑预览](evidence/stage2-forest-ridge-20261029/preview-sticker-r6.json)已实际查看，720×414、NPOT None，含原宿主背景并保持比例。R2构建及两次失败Player原始记录不覆盖。\n\n'
        + '[构建副作用恢复](evidence/stage2-forest-ridge-20261029/build-r3-side-effects-restored.json)仅恢复两份已确认动态字体和预加载列表至本轮实际未提交备份。[最终现场](evidence/stage2-forest-ridge-20261029/final-acceptance-verified-state.json)为非Play/Trial/清理/编译/更新、scriptCompilationFailed=false、timeScale1、运行玩家0、仅物理Keyboard、干净B02；B02中原制作PlayerController保留且IsRunning=false，不能为追求对象数0删除它。TMP源字体/材质/图集dirty为空；图窗口渲染另有原生TTF的只读NotEditable衍生Font Texture dirty，未保存或清除标记，TTF源字节保持。八节点/七连接图已打开，画布scale=(1,1)。\n\n'
        + '[15555文件基线保护](evidence/stage2-forest-ridge-20261029/protection-acceptance.json)记录19处预期变化、非预期0、旧候选/源场景/旧证据变化0、34包字体源保持及真实存储不变；新测试/证据/构建均用独立路径，没有提交、推送、发布、包升级或模板重部署。\n\n'
        + '| 项目 | 当前实际状态 |\n| --- | --- |\n'
        + '| E05-R1 | 源归属与接口候选继续补齐，仍部分；不把源盘点当独立实现 |\n'
        + '| E05-R2 | A/B旧限定通过保持；新O-K/K-F两处实测往返与同会话加载通过 |\n'
        + f'| E05-R3 / W19 | 八节点候选，本组Editor {count}/32项；其余森林/山顶与原三关全覆盖未完成 |\n'
        + '| E05-R4 / W20 | 固定100%编排、真实槽位、含背景等比预览；未评级、未制作X |\n'
        + '| W21 | 仅按本组实际回执签认；原三关逐关覆盖及插入组合整体未签收 |\n\n'
        + '第二阶段整体未签收，第三阶段不启动。上方“未Play/待授权”等属于制作时点，现已由本节接续状态更新。\n')
if start in text:
    text = text[:text.index(start)].rstrip()
file.write_text(text.rstrip() + body, encoding='utf-8')
print(json.dumps({'selected': count, 'samples': samples, 'pending': pending}, ensure_ascii=False))
