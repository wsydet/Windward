"""Compare this turn against the existing dirty workspace; never restore from Git."""
import hashlib
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
out = root / 'docs/implementation/evidence/stage2-forest-canopy-20261029'
read = lambda p: json.loads(p.read_text(encoding='utf-8-sig'))
digest = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()
baseline = read(root / '.utmp/stage2-forest-canopy-20261029/before.json')
expected = {
    'Assets/Game/Module/WindwardFlow/WindwardRoomDefinition.cs',
    'Assets/Game/Module/WindwardFlow/WindwardRoomGraph.cs',
    'Assets/Game/Module/WindwardFlow/WindwardLife.cs',
    'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomAuthoring.cs',
    'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomBoard.cs',
    'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomGraphWindow.cs',
    'docs/implementation/stage2-0243-acceptance-20261028.md',
    'docs/design/implementation/README.md',
    'docs/design/planning/decisions.md',
}
changes = [dict(path=p, before=sha, after=digest(root/p) if (root/p).exists() else None)
           for p, sha in baseline.items() if not (root/p).exists() or digest(root/p) != sha]
fonts = read(root/'docs/implementation/evidence/stage2-0243-followup-20261028/font-bytes-before.json')
store = read(root/'docs/implementation/evidence/stage2-0243-followup-20261028/real-store-check.json')
actual = {str(p): digest(p).upper() for p in Path(store['root']).rglob('*') if p.is_file()}
data = dict(protected=len(baseline), unchanged=len(baseline)-len(changes), changes=changes,
    unexpected=[r for r in changes if r['path'] not in expected],
    packageFontFiles=len(fonts), packageFontChanges=[r['path'] for r in fonts if digest(Path(r['path'])) != r['sha256'].lower()],
    realStoreUnchanged=actual == {p: sha.upper() for p,sha in store['files'].items()},
    previousCandidateAndEvidenceChanges=[r['path'] for r in changes if '/LevelAuthoring/' in r['path'] and not r['path'].endswith('.cs') or '/evidence/' in r['path']])
(out/'protection-final-with-acceptance.json').write_text(json.dumps(data, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps(data, ensure_ascii=False))
