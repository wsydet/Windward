"""Exact dirty-workspace baseline for the next isolated forest candidate; refuses to overwrite."""
import hashlib
import json
import shutil
from pathlib import Path

root = Path(__file__).resolve().parents[1]
backup = root / '.utmp/stage2-forest-branch-20261029'
out = root / 'docs/implementation/evidence/stage2-forest-branch-20261029'
if backup.exists() or out.exists():
    raise RuntimeError('Receipt roots already exist; preserve them.')
backup.mkdir(parents=True)
out.mkdir(parents=True)
paths = [p for directory in ['Assets', 'Packages', 'ProjectSettings', '.agents', 'docs', 'Tools']
         for p in (root / directory).rglob('*') if p.is_file()]
paths += [root / name for name in ['AGENTS.md', 'CLAUDE.md', 'Windward.slnx']]
baseline = {p.relative_to(root).as_posix(): hashlib.sha256(p.read_bytes()).hexdigest() for p in paths}
(backup / 'before.json').write_text(json.dumps(baseline, ensure_ascii=False, indent=2), encoding='utf-8')
for directory in ['Assets/Game/Module/WindwardFlow', 'Assets/Game/Module/WindwardPlayer']:
    for path in (root / directory).rglob('*.cs'):
        target = backup / 'before' / path.relative_to(root)
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(path, target)
shutil.copytree(root / 'Assets/GameResource/Resources/UI/Common/Fonts', backup / 'fonts')
shutil.copy2(root / 'ProjectSettings/ProjectSettings.asset', backup / 'ProjectSettings.asset')
print(json.dumps({'protected': len(baseline), 'backup': str(backup)}, ensure_ascii=False))
