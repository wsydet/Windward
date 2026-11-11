
if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

import json
from pathlib import Path
evidence=Path('docs/implementation/evidence/stage2-all-theme-migration-20261030')
source=json.loads((evidence/'summit-live-source.json').read_text(encoding='utf-8'))
catalog=json.loads(Path('docs/implementation/evidence/stage2-camera-rooms-20261028/segment-candidates.json').read_text(encoding='utf-8-sig'))
definitions=[
 ('1873305656','MoveWithCloud','随云移动',[396141561,2135680845]),
 ('845093209','WallAndJump','墙与跳跃',[1928488932,496011392,1162460003]),
 ('572574749','FromWallToCloud','从墙到云',[385420183,378386738,1995064917]),
 ('1352656841','TwoCloud','两朵云',[613322934,1576456167,671313029,1507455472]),
 ('519855983','FollowCloud','跟随云朵',[76595666,712251813,151652960,653300671,1961546920]),
 ('116232857','JumpToOtherSide','跳向另一边',[146416902,184977650,457064893,476202871]),
 ('811923621','FollowCloudToOtherSide','随云到另一边',[1208950963,701036187,1217947478,1827591542]),
 ('2115303512','NearTop','接近山顶',[1927208637]),
 ('1570297514','VeryClose','近在眼前',[187756240,335013128,1472142030,1902879274]),
 ('1296493808','Top','山顶',[]),
]
shared=['WindwardPlayer','WindwardSceneScope','WindwardCamera','WhiteboxLight','WindwardPlayerOccupancyPolicy','summit-challenge','summit-safe-entry','WindwardOriginalPresentation']
rows=[];owners={name:'host' for name in shared}
for block,name,title,extras in definitions:
    prefix='summit/'+block+'/'
    record=next(r for r in catalog['rooms'] if r['oldBlockId']=='summit/'+block)
    names=[r['name'] for r in source['roots'] if r['name'].startswith(prefix) or any(r['name'].startswith('summit/'+str(extra)+'/') for extra in extras)]
    if name=='Top':names.append('summit-exit')
    for item in names:
        if item in owners:raise RuntimeError('Duplicate root ownership: '+item)
        owners[item]=record['roomId']
    rows.append(dict(name=name,title=title+' · '+record['oldBlockName'].replace('LevelChip-',''),roomId=record['roomId'],block=record['oldBlockId'],cameraKey=record['cameraKey'],roots=names,cameraPosition=record['cameraPosition'],checkpointIds=[r['id'] for r in record['checkpoints']]))
actual={r['name'] for r in source['roots']}
assert set(owners)==actual,(actual-set(owners),set(owners)-actual)
dependencies=[{'room':rows[3]['roomId'],'requires':rows[2]['roomId'],'reason':'Original hazard 1995064917 extends across X100 to101.999847; retain whole hazard in FromWallToCloud, never split/duplicate.'},
              {'room':rows[7]['roomId'],'requires':rows[6]['roomId'],'reason':'Original hazard1217947478 extends across X260 to260.2501; retain whole hazard in FollowCloudToOtherSide.'}]
result=dict(source='Assets/Game/Levels/Windward/summit.unity',target='Assets/Game/Development/Windward/LevelAuthoring/AllThemes20261030/Summit',shared=shared,roots=owners,rooms=rows,dependencies=dependencies,
            scope='Reviewed explicit source-root ownership for batch conversion; not inferred from nearest camera. Original clouds/collapse/hazards stay intact; connection geometry will be surveyed separately.')
path=evidence/'summit-conversion-plan.json'
if path.exists():raise RuntimeError('Preserve prior plan')
path.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print(json.dumps({'roots':len(owners),'host':len(shared),'content':sum(len(r['roots']) for r in rows),'rooms':len(rows)},ensure_ascii=False))
