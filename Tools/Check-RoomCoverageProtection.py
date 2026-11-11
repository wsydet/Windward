"""Read-only comparison against this round's exact dirty-workspace baseline."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

import hashlib,json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
out=root/'docs/implementation/evidence/stage2-room-coverage-20261028'
def read(p): return json.loads(p.read_text(encoding='utf-8-sig'))
def digest(p): return hashlib.sha256(p.read_bytes()).hexdigest()
base=read(root/'.utmp/stage2-room-coverage-20261028/protected-before.json')
changes=[dict(path=p,before=h,after=digest(root/p) if (root/p).exists() else None) for p,h in base.items() if not (root/p).exists() or digest(root/p)!=h]
expected={
'Assets/Game/Module/WindwardFlow/WindwardLife.cs',
'Assets/Game/Module/WindwardFlow/WindwardRoomChapterParticipant.cs',
'Assets/Game/Module/WindwardFlow/WindwardRoomDefinition.cs',
'Assets/Game/Module/WindwardFlow/WindwardRoomGraph.cs',
'Assets/Game/Module/WindwardFlow/WindwardRoomTrial.cs',
'Assets/Game/Module/WindwardStickers/WindwardStickerPickup.cs',
'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardLevelAuthoringAdapter.cs',
'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomAuthoring.cs',
'docs/implementation/stage2-0243-acceptance-20261028.md',
'docs/design/editor/windward-room-graph-and-trials.md',
'docs/design/planning/decisions.md',
'docs/design/implementation/README.md'}
fonts=read(root/'docs/implementation/evidence/stage2-0243-followup-20261028/font-bytes-before.json')
fontchanges=[r['path'] for r in fonts if digest(Path(r['path'])).lower()!=r['sha256'].lower()]
store=read(root/'docs/implementation/evidence/stage2-0243-followup-20261028/real-store-check.json')
actual={str(p):digest(p).upper() for p in Path(store['root']).rglob('*') if p.is_file()}
real_before={p:h.upper() for p,h in store['files'].items()}
summary=dict(protected=len(base),unchanged=len(base)-len(changes),changes=changes,unexpected=[c for c in changes if c['path'] not in expected],packageFontFiles=len(fonts),packageFontChanges=fontchanges,realStoreRoot=store['root'],realStoreUnchanged=actual==real_before,realStoreFiles=actual,legacyPopulatedFixtureTested=False,previousABDirectoryUnchanged=all(not c['path'].startswith('Assets/Game/Development/Windward/LevelAuthoring/RoomProduct20261028/') for c in changes))
(out/'protection-final.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(summary,ensure_ascii=False))
