"""Record candidate preparation without promoting Edit checks to runtime acceptance."""
from pathlib import Path
import json
root=Path(__file__).resolve().parents[1]
line='十四节点森林双分支候选：Between Wall and Dandelion / Platformless Jump独立内容与Crossroad两新右口已制作，52根20地图/49行为引用、十二旧内容副本、24入口/2检查点/8局部点Edit预检及156预设捕获无错误；新制作器已MCP主动编译并加载。尚未本组Play/构建/路线/恢复，不计运行通过。原十二节点与已通过证据保持。E05-R1/R3仍部分，R4评级/X及W19—W21整体未签收，剩余森林/山顶仍在范围内，阶段3不启动。'
summary=root/'docs/implementation/evidence/stage2-forest-junction-20261029/runtime-summary.json'
if summary.exists():
    s=json.loads(summary.read_text(encoding='utf-8-sig'))
    line=f'十四节点森林双分支：本组已明确授权，选定Editor通过{len(s["selected"])}/{len(s["expected"])}项、{s["selectedFrames"]}采样；失败尝试与原始回执保留，正常清理后才计通过。限定Player通过{sum(n["passed"] for n in s["native"])}次，新构建按独立回执。原十二节点/证据保持；Crossroad自身检查点死亡恢复、其余分支/森林/山顶、评级/X与阶段2整体仍未签收，阶段3不启动。'
build_evidence=root/'docs/implementation/evidence/stage2-forest-junction-20261029'
if (build_evidence/'build-r2-result.json').exists() and summary.exists():
    line=line.replace('限定Player通过0次，新构建按独立回执。','R1/R2 Windows构建均0错误/0警告；两次Player场景断言通过但退出0xC0000005，整体0次通过。最新脚本已主动MCP编译/加载，6条既有空Editor asmdef诊断保留。')
for rel,link in [('docs/implementation/stage2-0243-acceptance-20261028.md','stage2-forest-junction-20261029.md'),('docs/design/implementation/README.md','../../implementation/stage2-forest-junction-20261029.md')]:
    p=root/rel;text=p.read_text(encoding='utf-8-sig');begin='<!-- JUNCTION:LIVE:BEGIN -->';end='<!-- JUNCTION:LIVE:END -->'
    block=begin+'\n> '+line+'详见[本组实际E/W与边界]('+link+')。\n'+end
    if begin in text:
        a=text.index(begin);b=text.index(end,a)+len(end);text=text[:a]+block+text[b:]
    else:
        at=text.index('\n')+1;text=text[:at]+'\n'+block+'\n'+text[at:]
    p.write_text(text,encoding='utf-8')
print('Updated main acceptance and implementation index with actual untested scope')
