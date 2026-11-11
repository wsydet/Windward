"""Check existing files against this turn's dirty-workspace bytes; no Git restoration."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

import hashlib
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
out = root / 'docs/implementation/evidence/stage2-forest-routes-20261029'
read = lambda path: json.loads(path.read_text(encoding='utf-8-sig'))
digest = lambda path: hashlib.sha256(path.read_bytes()).hexdigest()
baseline = read(root / '.utmp/stage2-forest-routes-20261029/before.json')
expected = {
    'Assets/Game/Development/Windward/LevelAuthoring/ForestBranch20261029/JumpMushroom.asset',
    'Assets/Game/Development/Windward/LevelAuthoring/ForestBranch20261029/MushroomForest.asset',
    'docs/implementation/stage2-0243-acceptance-20261028.md',
    'docs/implementation/stage2-forest-branch-20261029.md',
    'docs/design/implementation/README.md',
}
changes = [dict(path=path, before=sha, after=digest(root / path) if (root / path).exists() else None)
           for path, sha in baseline.items() if not (root / path).exists() or digest(root / path) != sha]
fonts = read(root / 'docs/implementation/evidence/stage2-0243-followup-20261028/font-bytes-before.json')
store = read(root / 'docs/implementation/evidence/stage2-0243-followup-20261028/real-store-check.json')
actual_store = {str(path): digest(path).upper() for path in Path(store['root']).rglob('*') if path.is_file()}
data = dict(protected=len(baseline), unchanged=len(baseline)-len(changes), changes=changes,
            unexpected=[row for row in changes if row['path'] not in expected],
            packageFontFiles=len(fonts), packageFontChanges=[row['path'] for row in fonts if digest(Path(row['path'])) != row['sha256'].lower()],
            projectFontChanges=[row['path'] for row in changes if '/Fonts/' in row['path']],
            realStoreUnchanged=actual_store == {path: sha.upper() for path, sha in store['files'].items()},
            oldEntranceCandidateUnchanged=not any('/ForestEntrance20261028/' in row['path'] for row in changes),
            previousABUnchanged=not any('/RoomProduct20261028/' in row['path'] for row in changes))
(out / 'protection-final.json').write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps(data, ensure_ascii=False))
