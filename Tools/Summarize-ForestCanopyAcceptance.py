"""Select final scoped passes without deleting any failed or superseded attempt."""
import json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
out=root/'docs/implementation/evidence/stage2-forest-canopy-20261029'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
states=[p+'_Single_'+s for p in ['MushroomForest','MushroomForest_Top','StandOnMantis','StandOnMantis_Right','BounceOtherWay'] for s in ['Locked','Ready','Spent']]
names=states+['M-S','S-O','CP-S','CP-O','S-Death','O-Death','S-Carrier','S-Platform','O-Platform','O-Mushroom98','O-Mushroom126','Cancel']
rows=[];failures=[]
for p in out.glob('editor-*/*.json'):
    if p.name.endswith('-cleanup.json') or p.name=='complete.json':continue
    d=read(p)
    if d.get('passed') is False:failures.append(dict(path=p.relative_to(root).as_posix(),failure=d.get('failure')))
for name in names:
    candidates=[p for p in out.glob('editor-*/'+name+'.json') if read(p).get('passed',read(p).get('cancelBeforeReady',False))]
    if not candidates:raise RuntimeError('No final pass: '+name)
    p=max(candidates,key=lambda p:p.stat().st_mtime_ns);d=read(p);cleanup=read(p.with_name(name+'-cleanup.json'))
    frames=d.get('frames',[])
    if any(f.get('MusicStarts')!=1 or f['run']!=d['initialRun'] for f in frames):raise RuntimeError('Ownership/run assertion: '+name)
    if not (name.startswith('CP-') or name.endswith('Death')) and any(f['player']!=d['initialPlayer'] for f in frames):raise RuntimeError('Player changed: '+name)
    if any(s['isDirty'] for s in cleanup['scenes']) or cleanup.get('LastError'):raise RuntimeError('Cleanup failed: '+name)
    rows.append(dict(name=name,path=p.relative_to(root).as_posix(),passed=True,samples=len(frames),cameraMismatch=d.get('cameraMismatchSamples',0),maxPlayers=d.get('maxPlayers',0),terminal=d.get('terminal'),cleanup=cleanup))
data=dict(scope='15 arrival states, 12 bounded passage/checkpoint/hazard/mechanism/cleanup cases; no full internal routes',selected=len(rows),samples=sum(r['samples'] for r in rows),cameraMismatch=sum(r['cameraMismatch'] for r in rows),maxPlayers=max(r['maxPlayers'] for r in rows),allPassed=True,allMusicStartsOne=True,allRunsStable=True,failedAttemptsRetained=failures,cases=rows)
(out/'editor-summary.json').write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in data.items() if k not in ['cases','failedAttemptsRetained']},ensure_ascii=False))
