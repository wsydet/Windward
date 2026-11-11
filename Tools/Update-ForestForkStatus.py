"""Update only current Fork status from preserved runtime receipts."""
from pathlib import Path
import json
root=Path(__file__).resolve().parents[1]
e=root/'docs/implementation/evidence/stage2-forest-fork-20261029'
j=json.loads((e/'runtime-summary.json').read_text(encoding='utf-8-sig'))
selected=len(j['selected']);total=len(j['expected']);remaining='、'.join(j['remaining']) or '无'
line=f'本轮实际回执：Editor选定{selected}/{total}项通过，{j["selectedFrames"]}采样；本组选定未完成项：{remaining}。原失败保留，须同时满足正式清理才计通过。'
work=root/'docs/implementation/stage2-forest-fork-20261029.md'
s=work.read_text(encoding='utf-8-sig');marker='<!-- FORK:ACTUAL:BEGIN -->';end='<!-- FORK:ACTUAL:END -->'
block=marker+'\n'+line+'\n'+end
if marker in s:a=s.index(marker);b=s.index(end,a)+len(end);s=s[:a]+block+s[b:]
else:s=s.replace('## E/W实际状态',block+'\n\n## E/W实际状态')
work.write_text(s,encoding='utf-8')
for rel,link in [('docs/implementation/stage2-0243-acceptance-20261028.md','stage2-forest-fork-20261029.md'),('docs/design/implementation/README.md','../../implementation/stage2-forest-fork-20261029.md')]:
 p=root/rel;s=p.read_text(encoding='utf-8-sig')
 marker='<!-- FORK:LIVE:BEGIN -->';end='<!-- FORK:LIVE:END -->'
 block=marker+'\n> 十节点验收增量：'+line+' R1 Windows构建38.34秒、错误/警告0；隔离Player内容4→2、原危险区死亡恢复/保存继续/Menu清理及退出0通过，完整主路线为Editor范围。Lonely返回原单向桥受阻后，只在新Fork副本清除两格并停用对应支撑，旧新映射/备份/41根20地图精确差异对照已保存；原候选和正式场景保持。构建及Player以独立回执为准。详见[实际E/W与未覆盖范围]('+link+')。第二阶段仍部分，评级/X和其余森林/山顶未完成，阶段3不启动。\n'+end
 if marker in s:a=s.index(marker);b=s.index(end,a)+len(end);s=s[:a]+block+s[b:]
 else:pos=s.index('\n')+1;s=s[:pos]+'\n'+block+'\n'+s[pos:]
 p.write_text(s,encoding='utf-8')
print(line)
