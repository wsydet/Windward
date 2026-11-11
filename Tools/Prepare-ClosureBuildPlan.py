
if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

from pathlib import Path
import json
root=Path(__file__).resolve().parents[1]
old='Assets/Game/Development/Windward/LevelAuthoring/AllThemes20261030'
new='Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031'
evidence=root/'docs/implementation/evidence/stage2-connection-closure-20261031'
plan=json.loads((root/'docs/implementation/evidence/stage2-all-theme-migration-20261030/build-plan-r2.json').read_text(encoding='utf-8-sig'))
plan['scenes']=[p.replace(old,new) for p in plan['scenes']]
firsts=['wwr-prologue-e918f1e550fd598f','wwr-forest-2df1548254742f3d','wwr-summit-395565921bbd0ba2']
plan['levels']=[{'LevelId':'windward-closure-route-'+theme.lower()+'chapter','path':new+'/Chapters/'+theme+'Chapter.asset','room':first,'chapter':theme+'_Graph'} for theme,first in zip(['Prologue','Forest','Summit'],firsts)]
plan['output']='Builds/Windows64/Stage2-ConnectionClosure-R1-20261031/Windward.exe'
plan['scope']='Fresh42-scene development build. Three explicit chapter default-entry load/continue/menu/quit checks; Editor physical exits tested separately. No claim of native full chapter routes or native chapter transfers.'
plan.pop('revisionReason',None)
assert len(plan['scenes'])==len(set(plan['scenes']))==42
assert all((root/path).exists() for path in plan['scenes'])
destination=evidence/'build-plan-r1.json'
if destination.exists():raise RuntimeError('Keep build plan')
destination.write_text(json.dumps(plan,ensure_ascii=False,indent=2),encoding='utf-8')
print(str(destination))
