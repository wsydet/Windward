"""Render non-connection checks from raw-result analysis; requests never count as passes."""
from pathlib import Path
import json
evidence=Path('docs/implementation/evidence/stage2-all-theme-migration-20261030')
data=json.loads((evidence/'runtime-summary-current.json').read_text(encoding='utf-8-sig'))
latest={r['id']:r for r in data['latest']}
selection=json.loads((evidence/'editor-batch-008149eb5295496cb75087c5baea21ef/complete.json').read_text(encoding='utf-8-sig'))['cases'] if (evidence/'editor-batch-008149eb5295496cb75087c5baea21ef/complete.json').exists() else None
# The explicit observer list is retained in request records as cases start. Include the planned stable identities separately.
summit=['MoveWithCloud','WallAndJump','FromWallToCloud','TwoCloud','FollowCloud','JumpToOtherSide','FollowCloudToOtherSide','NearTop','VeryClose','Top']
expected=[f'State-{chapter}-{state}' for chapter in ['Prologue','Forest','Summit'] for state in ['Locked','Ready','Spent']]
expected += [f'Cancel-{chapter}' for chapter in ['Prologue','Forest','Summit']]
expected += ['Death-Summit-'+room for room in summit]+['Death-Prologue-A','Death-Forest-RestoredBetween']
expected += [f'Wide-{direction}-{height}' for direction in ['WindToEnd','EndToWind'] for height in ['Middle','Upper']]
expected += ['Cloud-MoveWithCloud','Cloud-FollowCloud']
ids=sorted(id for id in latest if id.startswith('Default-'))+expected
assert len(ids)==62 and len(set(ids))==62
rows=['# 三主题非连接项目逐项验收','',
      '默认点32项与其余30项分别列出。通过必须同时有成功结果和正常清理回执；待执行不由其他项目推定。30组局部双向接口另见[连接矩阵](connection-status-current.md)。本表不代表所有内部路线、评级/X或章节转换签收。','',
      '| 用例 | 当前状态 | 结果依据 |','| --- | --- | --- |']
for identity in ids:
    row=latest.get(identity)
    if row is None: status='待执行 / 尚无完成回执';link='—'
    else:
        status='内容修订，待复验' if row.get('pendingRevalidation') else '通过' if row['passed'] else '结果已成功，待清理' if row['scenarioPassed'] else '中断' if row['aborted'] else '失败'
        relative=Path(row['path']).relative_to(evidence).as_posix();link=f'[原始JSON]({relative})'
    rows.append(f'| {identity} | {status} | {link} |')
(evidence/'check-status-current.md').write_text('\n'.join(rows)+'\n',encoding='utf-8')
print('Updated62-row check-status-current.md from immutable receipts')
