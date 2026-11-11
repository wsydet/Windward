"""Select actual passing Fork receipts only after healthy formal cleanup."""
from pathlib import Path
import json

root=Path(__file__).resolve().parents[1]
e=root/'docs/implementation/evidence/stage2-forest-fork-20261029'
states=[p+s for p in ['FlyingMantis_Top','FlyingMantis_Right','LonelySticker_Bottom','DandelionBounce_Left'] for s in ['_Single_Locked','_Single_Ready','_Single_Spent']]
expected=states+['F-L','F-D','Death-L','Death-D','Platform-D','D-178','D-192','D-203L','D-203R','D-203Low','D-205','Wind-D','Pickup-L','Cancel','L-MainSingle','F-L-MainAdjacent','D-MainSingle']
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
attempts=[]
for folder in e.glob('editor-*'):
    for p in folder.glob('*.json'):
        if p.name.endswith(('-live.json','-cleanup.json','-request.json','-plan.json')) or p.name=='complete.json':continue
        j=read(p);name=j.get('name',p.stem)
        if name not in expected:continue
        cp=p.with_name(name+'-cleanup.json');c=read(cp) if cp.exists() else None
        healthy=c is not None and not c.get('play') and not c.get('trial') and not c.get('cleaning') and c.get('LastError') is None and all(not s.get('isDirty') for s in c.get('scenes',[]))
        attempts.append(dict(name=name,path=p.relative_to(root).as_posix(),passed=j.get('passed',False),failure=j.get('failure'),cleanupHealthy=healthy,mtime=p.stat().st_mtime,frames=len(j.get('frames',[]))))
selected={}
for a in sorted(attempts,key=lambda a:a['mtime']):
    if a['passed'] and a['cleanupHealthy']:selected[a['name']]=a
native=[]
for p in e.glob('player-*/summary.json'):
    j=read(p);native.append(dict(path=p.relative_to(root).as_posix(),passed=j.get('scenarioPassed',False) and j.get('exitCode')==0,maxPlayers=j.get('maxPlayers'),maxDeaths=j.get('maxDeaths'),exitCode=j.get('exitCode')))
data=dict(scope='Only the explicitly authorized Lonely Sticker / Dandelion Bounce and declared Flying interfaces/neighbors',expected=expected,selected=selected,remaining=[n for n in expected if n not in selected],attempts=attempts,selectedFrames=sum(a['frames'] for a in selected.values()),native=native)
(e/'runtime-summary.json').write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(selected=len(selected),expected=len(expected),remaining=data['remaining'],attempts=len(attempts),samples=data['selectedFrames'],native=native),ensure_ascii=False))
