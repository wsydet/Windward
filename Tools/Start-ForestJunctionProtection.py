"""Preserve all twelve-node candidates and previous evidence before the next adjacent rooms."""
import hashlib,json,shutil,subprocess
from pathlib import Path
root=Path(__file__).resolve().parents[1]
backup=root/'.utmp/stage2-forest-junction-20261029'
out=root/'docs/implementation/evidence/stage2-forest-junction-20261029'
if backup.exists() or out.exists():raise RuntimeError('Use a fresh receipt root')
backup.mkdir(parents=True);out.mkdir(parents=True)
paths=[p for d in ['Assets','Packages','ProjectSettings','docs','Tools'] for p in (root/d).rglob('*') if p.is_file()]
(backup/'before.json').write_text(json.dumps({p.relative_to(root).as_posix():hashlib.sha256(p.read_bytes()).hexdigest() for p in paths},indent=2),encoding='utf-8')
for p in (root/'Assets/Game/Module/WindwardFlow').rglob('*.cs'):
    dst=backup/'before'/p.relative_to(root);dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,dst)
shutil.copytree(root/'Assets/GameResource/Resources/UI/Common/Fonts',backup/'fonts')
shutil.copy2(root/'ProjectSettings/ProjectSettings.asset',backup/'ProjectSettings.asset')
(backup/'git-status.txt').write_bytes(subprocess.check_output(['git','status','--porcelain=v1'],cwd=root))
print(json.dumps(dict(protected=len(paths),backup=str(backup)),ensure_ascii=False))
