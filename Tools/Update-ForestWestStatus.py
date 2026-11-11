"""Keep the new West scope distinct from the accepted fourteen-room sample."""
from pathlib import Path
root=Path(__file__).resolve().parents[1]
line='森林西侧Travel with Mantis/Falling Mantis：两份独立内容46根20地图、16节点15连接及180份预设已接线。上口两木支撑碰撞顶+0.03/出生+0.03候选已复验；四入口12状态、两往返完整邻居集合、两检查点原危险区恢复/保存继续、贴纸1/11/9、3蒲公英弹射/风门和部分载具蘑菇通过。R1/R2 Windows构建0错误/警告，限定R2 Player加载/继续/菜单清理并正常退出0；仍有局部机关和3完整路线输入失败在修复，不计W21或阶段2签收。原十四节点35/35及历史原生退出异常证据保持，不扩大调查；评级/X和全主题覆盖未完成。'
for rel,link in [('docs/implementation/stage2-0243-acceptance-20261028.md','stage2-forest-west-20261030.md'),('docs/design/implementation/README.md','../../implementation/stage2-forest-west-20261030.md')]:
 p=root/rel;text=p.read_text(encoding='utf-8-sig');begin='<!-- WEST:LIVE:BEGIN -->';end='<!-- WEST:LIVE:END -->';block=begin+'\n> '+line+'见[本轮实际E/W](<'+link+'>)。\n'+end
 if begin in text:
  a=text.index(begin);b=text.index(end,a)+len(end);text=text[:a]+block+text[b:]
 else:
  a=text.index('\n')+1;text=text[:a]+'\n'+block+'\n'+text[a:]
 p.write_text(text,encoding='utf-8')
print('Updated current West scope without promoting Edit evidence to runtime acceptance')
