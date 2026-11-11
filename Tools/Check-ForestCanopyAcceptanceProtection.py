"""Acceptance-turn protection includes the previously prepared six-node candidate."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

import hashlib,json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
baseline=read(root/'.utmp/stage2-forest-canopy-acceptance-20261029/before.json')
expected={'Assets/Game/Module/WindwardFlow/WindwardLife.cs','docs/implementation/stage2-forest-canopy-20261029.md','docs/implementation/stage2-0243-acceptance-20261028.md','docs/design/implementation/README.md','docs/design/planning/decisions.md','Tools/Check-ForestCanopyProtection.py'}
prefix='Assets/Game/Development/Windward/LevelAuthoring/ForestCanopy20261029/'
expected|={prefix+'StandOnMantis.asset',prefix+'StandOnMantis_Content.unity',prefix+'Editor/RoomPreviews/wwr-forest-7553d1e6c32e272b.png',prefix+'Editor/RoomPreviews/wwr-forest-7553d1e6c32e272b.png.meta'}
expected|={prefix+'MushroomForest.asset',prefix+'BounceOtherWay.asset'}
expected|={prefix+'StandOnMantis_'+scope+'_'+state+'_Config.asset' for scope in ['Single','Adjacent'] for state in ['Locked','Ready','Spent']}
changes=[dict(path=p,before=h,after=sha(root/p) if (root/p).exists() else None) for p,h in baseline.items() if not (root/p).exists() or sha(root/p)!=h]
data=dict(protected=len(baseline),unchanged=len(baseline)-len(changes),changes=changes,unexpected=[r for r in changes if r['path'] not in expected])
(root/'docs/implementation/evidence/stage2-forest-canopy-20261029/acceptance-protection-final.json').write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(data,ensure_ascii=False))
