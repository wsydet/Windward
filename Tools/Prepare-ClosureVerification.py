from pathlib import Path
import json
root=Path(__file__).resolve().parents[1]
evidence=root/'docs/implementation/evidence/stage2-connection-closure-20261031'
plan=json.loads((evidence/'build-plan-r1.json').read_text(encoding='utf-8-sig'))
plan['levels'][1]['room']='wwr-forest-0af5b60b7abb823f'
plan['revisionReason']='Use the actual first Forest node identity observed from the compiled candidate graph; preserve initial plan as a negative preparation record.'
destination=evidence/'build-plan-r2.json'
if destination.exists():raise RuntimeError('Keep prepared plan')
destination.write_text(json.dumps(plan,ensure_ascii=False,indent=2),encoding='utf-8')
ids=['Default-Forest-PlatformlessJump','Default-Forest-WindAboveMantis','Default-Summit-MoveWithCloud','Default-Summit-WallAndJump']
ids += ['PortState-'+name+'-'+state for name in ['PlatformlessJump','WindAboveMantis'] for state in ['Locked','Ready','Spent']]
ids += ['Edge-Forest-'+str(i).zfill(2) for i in [18,12,16,17]]
ids += ['Walk-Summit-00','Edge-Summit-01','Death-Forest-PlatformlessJump','Death-Forest-WindAboveMantis','Death-Summit-MoveWithCloud','Death-Summit-WallAndJump','Cancel-Forest','Cancel-Summit']
matrix={'status':'prepared-awaiting-explicit-long-run-authorization','editorCaseIds':ids,'chapterCaseThemes':['Prologue','Forest','Summit'],'editorStarts':len(ids)+3,'cases':'Four default starts, six new-port arrival states, new forest edge and three direct regressions, walking-only summit seam and adjacent edge, four checkpoint death/continue cases, two preparation cancellations, three local chapter exits with save/continue including completed ending. No full chapter/interior route signoff.','windows':'build-plan-r2.json; new42-scene output, no overwrite','player':'Three whitelisted chapter default-entry load/continue/menu/quit checks; native chapter transfers not claimed','estimate':'40-60 minutes, initialization and route-input repair time uncertain','scopeExclusions':['Other internal routes','Difficulty ratings/X','New abilities or formal unlock persistence','Formal route adoption','Native exit exception investigation'],'priorEvidence':'AllThemes20261030 and all earlier candidates/raw receipts remain read-only'}
(evidence/'targeted-matrix-r1.json').write_text(json.dumps(matrix,ensure_ascii=False,indent=2),encoding='utf-8')
source=(root/'Tools/Run-AllThemePlayer.py').read_text(encoding='utf-8-sig').replace('stage2-all-theme-migration-20261030','stage2-connection-closure-20261031').replace('stage2-all-theme-batch-20261030','stage2-connection-closure-20261031')
runner=root/'Tools/Run-ConnectionClosurePlayer.py'
if runner.exists():raise RuntimeError('Keep prepared runner')
runner.write_text(source,encoding='utf-8')
print(json.dumps({'editorWorldCases':len(ids),'chapterCases':3,'totalEditorStarts':len(ids)+3,'player':3,'status':matrix['status']}))
