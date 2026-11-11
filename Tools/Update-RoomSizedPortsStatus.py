"""Reconcile the narrow verified revision into the two continuation entry points."""
from pathlib import Path
root=Path(__file__).resolve().parents[1]
line='2026-10-30尺寸接口修订：用户确认1×1=12、1×2/2×1=18、1×3=24，四边均显示可配置槽，同边可以进出。独立ForestWestPorts候选16节点/15连接/180预设完成旧槽映射；16内容对照、24入口/2检查点Edit预检、9项限定运行、新Windows构建及限定Player加载/保存继续/菜单清理与退出0通过。20项目字体/34包字体及旧候选证据按最终保护核对，W21与阶段2仍不签收。原West31/33保持，Travel上口与两完整路线尚待；评级/X、其他森林及山顶继续后续。'
for rel,link in [('docs/implementation/stage2-0243-acceptance-20261028.md','stage2-room-sized-ports-20261030.md'),('docs/design/implementation/README.md','../../implementation/stage2-room-sized-ports-20261030.md')]:
    p=root/rel;text=p.read_text(encoding='utf-8-sig');begin='<!-- SIZED-PORTS:LIVE:BEGIN -->';end='<!-- SIZED-PORTS:LIVE:END -->'
    block=begin+'\n> '+line+'见[实际E/W和回执](<'+link+'>)。\n'+end
    if begin in text:
        a=text.index(begin);b=text.index(end,a)+len(end);text=text[:a]+block+text[b:]
    else:
        a=text.index('\n')+1;text=text[:a]+'\n'+block+'\n'+text[a:]
    # Keep the preceding West cohort's totals honest without reassigning its old evidence.
    if '<!-- WEST:LIVE:BEGIN -->' in text:
        a=text.index('<!-- WEST:LIVE:BEGIN -->');b=text.index('<!-- WEST:LIVE:END -->',a)
        old=text[a:b]
        old=old.replace('仍有局部机关和3完整路线输入失败在修复','已核对31/33通过；Travel两条完整路线仍未通过')
        text=text[:a]+old+text[b:]
    p.write_text(text,encoding='utf-8')
print('Updated continuation scope; no all-theme or W21 sign-off.')
