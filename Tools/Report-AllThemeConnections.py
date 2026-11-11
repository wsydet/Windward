"""Human-readable view over the declared matrix and latest cleaned receipts; no Unity mutations."""
import json
from pathlib import Path
evidence=Path('docs/implementation/evidence/stage2-all-theme-migration-20261030')
matrix=json.loads((evidence/'centralized-connection-matrix-r2.json').read_text(encoding='utf-8-sig'))
summary=json.loads((evidence/'runtime-summary-current.json').read_text(encoding='utf-8-sig'))
latest={row['id']:row for row in summary['latest']}
names={row['RoomId']:Path(row['ContentScenePath']).stem.replace('_Content','') for row in matrix['rooms']}
indices={chapter:0 for chapter in ['Prologue','Forest','Summit']}
lines=['# 三主题连接验收当前矩阵','',
       '每行是一组声明的双向接口。通过仅指本组真实输入的局部往返、落脚、玩家/会话/镜头和期望加载集合；不代替完整内部路线。原始失败保留，最新结果必须同时有正常清理回执。','',
       '| 用例 | 两端小关 | 接口 | 最新结果 | 回执 |','| --- | --- | --- | --- | --- |']
for edge in matrix['connections']:
    chapter=edge['chapter'];index=indices[chapter];indices[chapter]+=1;identity=f'Edge-{chapter}-{index:02d}'
    row=latest.get(identity)
    status='未运行'
    link='—'
    if row:
        status='旧规则结果，待复验' if row.get('pendingRevalidation') else '通过' if row['passed'] else '中断' if row.get('aborted') else '失败' if not row['scenarioPassed'] else '待清理'
        relative=Path(row['path']).relative_to(evidence).as_posix()
        link=f'[原始JSON]({relative})'
    lines.append(f'| {identity} | {names[edge["fromRoom"]]} ↔ {names[edge["toRoom"]]} | {edge["fromPort"]} ↔ {edge["toPort"]} | {status} | {link} |')
lines.extend(['','山顶首组普通跳往返通过，但平齐地形的步行卡边单列保留，见[接口运行观测](../../stage2-all-theme-interface-observations-20261030.md)。未声明的Platformless↔Wind及章节转换不进入这30组，评级/X和新能力不在本组范围。',''])
(evidence/'connection-status-current.md').write_text('\n'.join(lines),encoding='utf-8')
print('Updated30-row connection-status-current.md from raw receipts')
