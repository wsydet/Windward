"""Select only actual passing receipts with healthy formal trial cleanup."""
import json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
e=root/'docs/implementation/evidence/stage2-forest-junction-20261029'
states=[p+s for p in ['Crossroad_RightSlot0','Crossroad_RightSlot2','BetweenWallDandelion_Left','PlatformlessJump_Left'] for s in ['_Single_Locked','_Single_Ready','_Single_Spent']]
expected=states+['C-B','C-P','Save-B','Save-P','Death-B','Death-P','Platform-B','Platform-P1','Platform-P2','Dandelion-BLow','Dandelion-BHigh','Dandelion-BRightLow','Dandelion-BRightHigh','Dandelion-P1','Dandelion-P2','Mushroom-B','Mushroom-P1','Mushroom-P2','Pickup-B','B-MainSingle','C-B-MainAdjacent','P-MainSingle','Cancel']
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
entrance_revision=e/'port-r2-recoil-revision.json'
entrance_revision_time=entrance_revision.stat().st_mtime if entrance_revision.exists() else None
attempts=[]
for folder in e.glob('editor-*'):
    for p in folder.glob('*.json'):
        if p.name.endswith(('-live.json','-cleanup.json','-request.json','-plan.json')) or p.name=='complete.json':continue
        j=read(p);name=j.get('name',p.stem)
        if name not in expected:continue
        cp=p.with_name(name+'-cleanup.json');c=read(cp) if cp.exists() else None
        healthy=c is not None and not c.get('play') and not c.get('trial') and not c.get('cleaning') and c.get('LastError') is None and all(not s.get('isDirty') for s in c.get('scenes',[]))
        superseded=entrance_revision_time is not None and name.startswith('PlatformlessJump_Left_Single_') and p.stat().st_mtime<entrance_revision_time
        attempts.append(dict(name=name,path=p.relative_to(root).as_posix(),passed=j.get('passed',False),failure=j.get('failure'),cleanupHealthy=healthy,supersededByEntranceRevision=superseded,mtime=p.stat().st_mtime,frames=len(j.get('frames',[]))))
selected={}
for a in sorted(attempts,key=lambda a:a['mtime']):
    if a['passed'] and a['cleanupHealthy'] and not a['supersededByEntranceRevision']:selected[a['name']]=a
native=[]
for p in e.glob('player-*/summary.json'):
    j=read(p);native.append(dict(path=p.relative_to(root).as_posix(),passed=j.get('scenarioPassed',False) and j.get('exitCode')==0,maxPlayers=j.get('maxPlayers'),maxDeaths=j.get('maxDeaths'),exitCode=j.get('exitCode')))
data=dict(scope='Authorized Between/Platformless and declared Crossroad neighbors only; Crossroad own-checkpoint recovery excluded',expected=expected,selected=selected,remaining=[n for n in expected if n not in selected],attempts=attempts,selectedFrames=sum(a['frames'] for a in selected.values()),native=native)
(e/'runtime-summary.json').write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(selected=len(selected),expected=len(expected),remaining=data['remaining'],attempts=len(attempts),samples=data['selectedFrames'],native=native),ensure_ascii=False))
