"""Summarize retained attempts; passing receipts also require healthy formal cleanup."""
from pathlib import Path
import json

root=Path(__file__).resolve().parents[1]
e=root/'docs/implementation/evidence/stage2-forest-ridge-20261029'
states=[p+s for p in ['BounceOtherWay_Top','StickerBehind_Bottom','StickerBehind_Right','FlyingMantis_Left'] for s in ['_Single_Locked','_Single_Ready','_Single_Spent']]
expected=states+['O-K','K-F','Death-K0','Death-K1','Death-F0','Death-F1','Platform-K0','Platform-K1','Platform-F','Mushroom-K110','Mushroom-K116','Mushroom-F143','Mushroom-F156','Mushroom-F161','Carrier-F','Pickup-K','Cancel','K-MainSingle','K-MainAdjacent','F-MainSingle']
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
attempts=[]
for folder in e.glob('editor-*'):
    for p in folder.glob('*.json'):
        if p.name.endswith(('-live.json','-cleanup.json','-request.json')) or p.name=='complete.json':continue
        j=read(p)
        name=j.get('name',p.stem)
        if name not in expected:continue
        cleanup=p.with_name(name+'-cleanup.json')
        c=read(cleanup) if cleanup.exists() else None
        healthy=c is not None and not c.get('play') and not c.get('trial') and not c.get('cleaning') and c.get('LastError') is None and all(not s.get('isDirty') for s in c.get('scenes',[]))
        attempts.append(dict(name=name,path=p.relative_to(root).as_posix(),passed=j.get('passed',False),failure=j.get('failure'),cleanupHealthy=healthy,mtime=p.stat().st_mtime,frames=len(j.get('frames',[]))))
selected={}
seam=e/'return-seam-r6.json'
revision_at=seam.stat().st_mtime if seam.exists() else 0
affected={f'StickerBehind_Bottom_Single_{state}' for state in ['Locked','Ready','Spent']}
for a in sorted(attempts,key=lambda a:a['mtime']):
    a['currentCandidate']=not (a['name'] in affected and a['mtime']<revision_at)
    if a['passed'] and a['cleanupHealthy'] and a['currentCandidate']:selected[a['name']]=a
native=[]
for p in e.glob('player-*/summary.json'):
    j=read(p);native.append(dict(path=p.relative_to(root).as_posix(),passed=j.get('scenarioPassed',False) and j.get('exitCode')==0,currentCandidate=p.stat().st_mtime>=revision_at,deaths=j.get('maxDeaths'),maxPlayers=j.get('maxPlayers'),exitCode=j.get('exitCode')))
data=dict(scope='Only the explicitly authorized two new forest rooms, Bounce upper entrance and existing neighbors',expected=expected,selected=selected,remaining=[n for n in expected if n not in selected],attempts=attempts,selectedFrames=sum(a['frames'] for a in selected.values()),native=native,hiddenScreenshots='Black; retained but not used as visual acceptance')
out=e/'runtime-summary.json';out.write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(selected=len(selected),expected=len(expected),remaining=data['remaining'],attempts=len(attempts),selectedFrames=data['selectedFrames'],native=native),ensure_ascii=False))
