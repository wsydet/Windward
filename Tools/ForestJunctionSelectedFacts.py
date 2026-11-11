"""Summarize measured values from selected, cleaned Editor receipts."""
import json
from pathlib import Path

root=Path(__file__).resolve().parents[1]
e=root/'docs/implementation/evidence/stage2-forest-junction-20261029'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
summary=read(e/'runtime-summary.json')
rows={}
for name,selected in summary['selected'].items():
    d=read(root/selected['path']);t=d.get('terminal') or {};m=d.get('mechanisms') or {}
    rows[name]=dict(path=selected['path'],elapsed=t.get('elapsed'),frames=selected['frames'],
        initialPlayer=d.get('initialPlayer'),finalPlayer=t.get('player'),initialRun=d.get('initialRun'),finalRun=t.get('run'),
        x=t.get('x'),y=t.get('y'),ground=t.get('ground'),health=t.get('health'),checkpoint=t.get('checkpoint'),
        currentRoom=t.get('room'),loaded=t.get('loaded'),crossings=t.get('crossings'),loads=t.get('LoadCount'),unloads=t.get('UnloadCount'),
        maxPlayers=d.get('maxPlayers'),cameraMismatch=d.get('cameraMismatch'),recoveries=d.get('recoveries'),deathImpulses=d.get('deathImpulses'),
        deathContacts=d.get('deathContacts'),generated=t.get('GeneratedCount'),launched=d.get('launched'),mechanisms=m)
failures=[a for a in summary['attempts'] if not a['passed']]
result=dict(selected=len(rows),expected=len(summary['expected']),attempts=len(summary['attempts']),failures=len(failures),
    selectedFrames=summary['selectedFrames'],allSelectedHealthy=all(a['cleanupHealthy'] for a in summary['selected'].values()),
    failedAttempts=failures,rows=rows)
(e/'selected-facts.json').write_text(json.dumps(result,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:result[k] for k in ['selected','expected','attempts','failures','selectedFrames','allSelectedHealthy']}))
for name in ['C-B','C-P','Death-B','Death-P','B-MainSingle','C-B-MainAdjacent','P-MainSingle']:
    print(name,json.dumps(rows.get(name),ensure_ascii=False))
