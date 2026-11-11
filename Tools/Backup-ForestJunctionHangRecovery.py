"""Preserve on-disk authoring work before any user-approved Unity restart.

This does not save or recover the unresponsive editor's in-memory state.
It does not request compilation, restore files, or terminate processes.
"""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

from pathlib import Path
import datetime
import hashlib
import json
import shutil
import subprocess

root = Path(__file__).resolve().parents[1]
stamp = datetime.datetime.now(datetime.timezone.utc).strftime('%Y%m%dT%H%M%S%fZ')
dest = root / '.utmp/stage2-forest-junction-20261029' / ('hang-recovery-' + stamp)
dest.mkdir(parents=True, exist_ok=False)
paths = set()

def include(relative):
    path = root / relative
    if path.is_file():
        paths.add(path)
    elif path.is_dir():
        paths.update(p for p in path.rglob('*') if p.is_file())

for relative in [
    'Assets/Game/Development/Windward/LevelAuthoring/ForestJunction20261029',
    'Assets/Game/Development/Windward/LevelAuthoring/ForestJunction20261029.meta',
    'Assets/Game/Module/WindwardFlow',
    'Assets/GameResource/Resources/UI/Common/Fonts',
    'Packages/manifest.json', 'Packages/packages-lock.json',
    'docs/implementation/evidence/stage2-forest-junction-20261029',
    'docs/implementation/stage2-forest-junction-20261029.md',
    'docs/implementation/stage2-0243-acceptance-20261028.md',
    'docs/design/implementation/README.md',
    'Library/LastSceneManagerSetup.txt',
]:
    include(relative)
for p in (root / 'ProjectSettings').iterdir():
    if p.is_file():
        paths.add(p)
for p in (root / 'Tools').glob('*ForestJunction*'):
    if p.is_file():
        paths.add(p)
recovery_dirs = []
temp = root / 'Temp'
if temp.exists():
    for p in temp.iterdir():
        if p.is_dir() and 'backup' in p.name.lower():
            recovery_dirs.append(p.relative_to(root).as_posix())
            include(p.relative_to(root))

rows, errors = [], []
for source in sorted(paths):
    relative = source.relative_to(root)
    target = dest / 'files' / relative
    try:
        target.parent.mkdir(parents=True, exist_ok=True)
        before = hashlib.sha256(source.read_bytes()).hexdigest()
        shutil.copy2(source, target)
        copied = hashlib.sha256(target.read_bytes()).hexdigest()
        after = hashlib.sha256(source.read_bytes()).hexdigest()
        rows.append(dict(path=relative.as_posix(), bytes=target.stat().st_size,
                         sha256=copied, sourceStable=before == copied == after))
    except Exception as error:
        errors.append(dict(path=relative.as_posix(), error=str(error)))

for name, args in [('git-status.txt', ['status', '--porcelain=v1']),
                   ('unstaged.patch', ['diff', '--binary']),
                   ('staged.patch', ['diff', '--cached', '--binary'])]:
    result = subprocess.run(['git'] + args, cwd=root, capture_output=True)
    (dest / name).write_bytes(result.stdout)
    if result.returncode:
        errors.append(dict(command='git ' + ' '.join(args), error=result.stderr.decode(errors='replace')))

screenshot = Path('C:/Users/wuyu/AppData/Local/Temp/codex-clipboard-6c652158-b6da-41ee-878b-76638dab2c59.png')
if screenshot.is_file():
    shutil.copy2(screenshot, dest / 'user-reported-hang.png')

receipt = dict(workspace=str(root), backup=str(dest), fileCount=len(rows),
               totalBytes=sum(r['bytes'] for r in rows), errors=errors,
               changedDuringBackup=[r['path'] for r in rows if not r['sourceStable']],
               unityRecoveryDirectories=recovery_dirs,
               memoryStatePreserved=False, compilationVerified=False,
               processTerminated=False, files=rows)
(dest / 'manifest.json').write_text(json.dumps(receipt, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({k:v for k,v in receipt.items() if k != 'files'}, ensure_ascii=False))
