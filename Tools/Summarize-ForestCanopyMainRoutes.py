"""Select only real completed main-route passes; retain every failed attempt."""
import json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
out=root/'docs/implementation/evidence/stage2-forest-main-routes-20261029'
cases=['S-MainSingle','S-MainAdjacent','O-MainSingle']
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
selected=[];attempts=[]
for case in cases:
 candidates=[]
 for p in sorted(out.glob('editor-*/'+case+'.json'),key=lambda p:p.stat().st_mtime):
  d=read(p);cleanup=p.with_name(case+'-cleanup.json');c=read(cleanup) if cleanup.exists() else None
  completed=c is not None and not c['play'] and not c['trial'] and not c['cleaning'] and c['LastError'] is None
  attempts.append(dict(path=p.relative_to(root).as_posix(),case=case,passed=d['passed'],cleanup=completed,failure=d['failure'],phase=d['phase']))
  if d['passed'] and completed:candidates.append((p,d))
 if candidates:
  p,d=candidates[-1];f=d['frames'];t=d['terminal']
  assert all(r['run']==d['initialRun'] and r['player']==d['initialPlayer'] and r['health']>0 and r['musicStarts']==1 for r in f)
  assert d['recoveries']==d['deathImpulses']==d['cameraMismatch']==0 and d['maxPlayers']==1
  selected.append(dict(case=case,path=p.relative_to(root).as_posix(),samples=len(f),seconds=t['elapsed'],player=d['initialPlayer'],run=d['initialRun'],cameraMismatch=d['cameraMismatch'],maxPlayers=d['maxPlayers'],recoveries=d['recoveries'],deathImpulses=d['deathImpulses'],rode=d.get('rode'),carrierDriven=d.get('carrierDriven'),launched=d['launched'],stepped=d['stepped'],terminal={k:t[k] for k in ['x','y','ground','health','room','loaded','crossings','LoadCount','UnloadCount','checkpoint','musicStarts','GeneratedCount','FlagJumpCount']}))
data=dict(passed=len(selected)==len(cases),selected=selected,pending=[c for c in cases if not any(s['case']==c for s in selected)],samples=sum(s['samples'] for s in selected),attempts=attempts)
(out/'summary.json').write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(passed=data['passed'],selected=selected,pending=data['pending'],samples=data['samples'],failedAttempts=sum(not a['passed'] for a in attempts)),ensure_ascii=False))
