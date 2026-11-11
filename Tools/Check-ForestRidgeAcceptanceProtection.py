"""Compare this authorization turn's dirty baseline without restoring any files."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

import hashlib
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
read = lambda p: json.loads(p.read_text(encoding='utf-8-sig'))
digest = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()
baseline = read(root / '.utmp/stage2-forest-ridge-acceptance-20261029/before.json')
prefix = 'Assets/Game/Development/Windward/LevelAuthoring/ForestRidge20261029/'
expected = {
    'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestRidgeBuilder.cs',
    prefix + 'FlyingMantis.asset',
    prefix + 'StickerBehind.asset',
    prefix + 'StickerBehind_Content.unity',
    'docs/implementation/stage2-forest-ridge-20261029.md',
    'docs/implementation/stage2-0243-acceptance-20261028.md',
    'docs/design/implementation/README.md',
} | {prefix + f'FlyingMantis_Left_{mode}_{state}_Config.asset'
     for mode in ('Single', 'Adjacent') for state in ('Locked', 'Ready', 'Spent')} | {
     prefix + f'StickerBehind_Bottom_{mode}_{state}_Config.asset'
     for mode in ('Single', 'Adjacent') for state in ('Locked', 'Ready', 'Spent')}
changes = [dict(path=p, before=h, after=digest(root / p) if (root / p).exists() else None)
           for p, h in baseline.items() if not (root / p).exists() or digest(root / p) != h]
fonts = read(root / 'docs/implementation/evidence/stage2-0243-followup-20261028/font-bytes-before.json')
store = read(root / 'docs/implementation/evidence/stage2-0243-followup-20261028/real-store-check.json')
actual = {str(p): digest(p).upper() for p in Path(store['root']).rglob('*') if p.is_file()}
data = dict(protected=len(baseline), unchanged=len(baseline) - len(changes), changes=changes,
            unexpected=[c for c in changes if c['path'] not in expected],
            packageFontFiles=len(fonts),
            packageFontChanges=[f['path'] for f in fonts if digest(Path(f['path'])) != f['sha256'].lower()],
            realStoreUnchanged=actual == {p: h.upper() for p, h in store['files'].items()},
            previousEvidenceChanges=[c['path'] for c in changes if '/evidence/' in c['path']],
            sourceOrPreviousCandidateChanges=[c['path'] for c in changes if c['path'].endswith('.unity') and not c['path'].startswith(prefix) or
                '/LevelAuthoring/' in c['path'] and not c['path'].startswith(prefix) and not c['path'].endswith('.cs')])
(root / 'docs/implementation/evidence/stage2-forest-ridge-20261029/protection-acceptance.json').write_text(
    json.dumps(data, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({k: v for k, v in data.items() if k != 'changes'}, ensure_ascii=False))
