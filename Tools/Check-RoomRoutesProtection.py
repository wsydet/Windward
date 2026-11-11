"""Compare this round against the exact pre-existing dirty-workspace bytes, without restoring Git files."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

import hashlib
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
evidence = root / 'docs/implementation/evidence/stage2-room-routes-20261028'

def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))

def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

baseline = read(root / '.utmp/stage2-room-routes-20261028/before.json')
expected = {
    'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomCoverageAcceptance.cs',
    'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomGraphWindow.cs',
    'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomBoard.cs',
    'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomBoard.uss',
    'Assets/Game/Development/Windward/LevelAuthoring/RoomCoverage20261028/PrologueC.asset',
    'docs/implementation/stage2-0243-acceptance-20261028.md',
    'docs/implementation/stage2-room-coverage-20261028.md',
    'docs/implementation/stage2-room-graph-ui-20261028.md',
    'docs/design/implementation/README.md',
}
changes = [dict(path=path, before=sha, after=digest(root / path) if (root / path).exists() else None)
           for path, sha in baseline.items() if not (root / path).exists() or digest(root / path) != sha]
fonts = read(root / 'docs/implementation/evidence/stage2-0243-followup-20261028/font-bytes-before.json')
font_changes = [row['path'] for row in fonts if digest(Path(row['path'])) != row['sha256'].lower()]
store = read(root / 'docs/implementation/evidence/stage2-0243-followup-20261028/real-store-check.json')
actual_store = {str(path): digest(path).upper() for path in Path(store['root']).rglob('*') if path.is_file()}
result = dict(protected=len(baseline), unchanged=len(baseline)-len(changes), changes=changes,
              unexpected=[row for row in changes if row['path'] not in expected],
              packageFontFiles=len(fonts), packageFontChanges=font_changes,
              realStoreUnchanged=actual_store == {path: sha.upper() for path, sha in store['files'].items()},
              projectFontChanges=[row['path'] for row in changes if '/Fonts/' in row['path']],
              previousABUnchanged=not any('/RoomProduct20261028/' in row['path'] for row in changes),
              originalScenesUnchanged=not any(row['path'] in {'Assets/Game/Levels/Windward/prologue.unity', 'Assets/Game/Levels/Windward/forest.unity', 'Assets/Game/Levels/Windward/summit.unity'} for row in changes))
(evidence / 'protection-final.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps(result, ensure_ascii=False))
