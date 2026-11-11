"""Summarize the explicitly selected startup cases, never infer a full-route pass."""
import json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
out=root/'docs/implementation/evidence/stage2-forest-startup-20261029'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
selected={'Dynamic':'dynamic-53d3d3cebdc542ad9f06a0d3b85d9601','Static':'static-44856ad97fbc4d82b3f147dd54a79c9e','Cancel':'cancel-8c90ae1d73664b2088812b9ad271b45d'}
rows=[]
for mode,name in selected.items():
 d=read(out/name/'result.json');c=read(out/name/'cleanup.json')
 clean=not c['play'] and not c['trial'] and not c['cleaning'] and c['LastError'] is None and c['timeScale']==1
 assert d['passed'] and clean
 rows.append(dict(mode=mode,path=(out/name/'result.json').relative_to(root).as_posix(),passed=d['passed'],cleanup=clean,cycle=d.get('cycle'),firstReady=d.get('firstReady'),cancelBeforeReady=d.get('cancelBeforeReady')))
native_name='player-8058841b6b0c4c40899ac4d59b9e37fb'
n=read(out/native_name/'summary.json')
assert n['passed'] and n['exitCode']==0 and n['maxPlayers']==1 and not n['errors']
native=dict(path=(out/native_name/'summary.json').relative_to(root).as_posix(),passed=True,exitCode=n['exitCode'],maxPlayers=n['maxPlayers'],errors=n['errors'],menuPlayers=n['menu']['playerCount'],run=n['newGame']['first']['RunId'])
for key in ['newGame','continued']:
 d=n[key];assert d['passed'] and d['first']['deaths']==d['stable']['deaths']==0
 native[key]=dict(first={k:d['first'][k] for k in ['x','y','ground','state','deaths','playerIdentity']},stable={k:d['stable'][k] for k in ['x','y','ground','state','deaths','playerIdentity']})
data=dict(passed=True,scope='Loading pause, accepted-entry cancellation cleanup, dynamic initial clearance, native new/continue jump-away and menu/exit only',editor=rows,clearance=read(out/'clearance-isolated-r2.json'),build=read(out/'build-r2.json'),native=native,notCovered=['Natural death and complete rebirth at the volatile local start','Full main routes in the standalone Player','Other forest/summit rooms, difficulty grades and X'])
(out/'summary.json').write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(dict(passed=data['passed'],editorCases=len(rows),native=native,notCovered=data['notCovered']),ensure_ascii=False))
