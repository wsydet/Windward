from pathlib import Path
root=Path(__file__).resolve().parents[1]
status='2026-10-31补边与章节候选已制作：Platformless↔Wind实际竖井/端口、山顶首接口局部坡形碰撞接缝、三主题显式章节路线与原事务接线。MCP编译R4已确认加载，14入口及新口/局部出口Edit预检无错误，334地图/75危险区/668源根源核对通过；新增33格差异已记录。旧候选与92项通过证据保持。本组25项定向运行、新Windows/限定Player尚未执行；用户已暂缓长测试，不自动启动，不计运行通过或阶段2签收。旧92项只覆盖原版本。'
for relative,link in [('docs/implementation/stage2-0243-acceptance-20261028.md','../archive/stages/stage2-connection-closure-20261031.md'),('docs/design/implementation/README.md','../../archive/stages/stage2-connection-closure-20261031.md')]:
    path=root/relative;text=path.read_text(encoding='utf-8-sig')
    begin='<!-- CONNECTION-CLOSURE:BEGIN -->';end='<!-- CONNECTION-CLOSURE:END -->'
    block=begin+'\n> '+status+'见[本轮接续与E/W](<'+link+'>)。\n'+end+'\n\n'
    if begin in text:
        a=text.index(begin);b=text.index(end,a)+len(end);text=text[:a]+block.rstrip()+text[b:]
    else:text=block+text
    path.write_text(text,encoding='utf-8')
print('Updated current E/W entry; retained original AllThemes current/history blocks and raw receipts')
