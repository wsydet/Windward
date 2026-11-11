"""Update the selected Hub acceptance status without changing historical receipts."""
from pathlib import Path
import json

root=Path(__file__).resolve().parents[1]
e=root/'docs/implementation/evidence/stage2-forest-hub-20261029'
j=json.loads((e/'runtime-summary.json').read_text(encoding='utf-8-sig'))
selected=len(j['selected']);total=len(j['expected'])
native_passed=sum(n['passed'] for n in j['native'])
remaining='、'.join(j['remaining']) or '无'
line=f'本组选定Editor已通过{selected}/{total}项、{j["selectedFrames"]}采样；选定未完成项：{remaining}。限定Player通过{native_passed}次，构建以本组独立回执为准。'

def replace_block(path,begin,end,body):
    text=path.read_text(encoding='utf-8-sig')
    block=begin+'\n'+body+'\n'+end
    if begin in text:
        a=text.index(begin);b=text.index(end,a)+len(end);text=text[:a]+block+text[b:]
    else:
        at=text.index('\n')+1;text=text[:at]+'\n'+block+'\n'+text[at:]
    path.write_text(text,encoding='utf-8')

replace_block(root/'docs/implementation/stage2-forest-hub-20261029.md','<!-- HUB:ACTUAL:BEGIN -->','<!-- HUB:ACTUAL:END -->',line)
for rel,link in [('docs/implementation/stage2-0243-acceptance-20261028.md','stage2-forest-hub-20261029.md'),('docs/design/implementation/README.md','../../implementation/stage2-forest-hub-20261029.md')]:
    replace_block(root/rel,'<!-- HUB:LIVE:BEGIN -->','<!-- HUB:LIVE:END -->','> Rest／Crossroad十二节点：'+line+' 旧十节点和证据保持；Crossroad自身危险区恢复未覆盖。序章已有A—D样板，山顶独立小关仍在后续安排；原三主题覆盖、评级/X及阶段2整体尚未完成。见[实际状态与E/W]('+link+')。')
print(line)
