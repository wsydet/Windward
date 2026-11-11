from pathlib import Path
import hashlib,json,shutil,subprocess
root=Path(__file__).resolve().parents[1]
backup=root/'.utmp/stage2-travel-upper-20261030'
e=root/'docs/implementation/evidence/stage2-travel-upper-20261030'
if backup.exists() or e.exists():raise RuntimeError('Keep prior run; choose a new revision')
backup.mkdir(parents=True);e.mkdir(parents=True)
files=[p for d in ['Assets','Packages','ProjectSettings','docs','Tools'] for p in (root/d).rglob('*') if p.is_file()]
(backup/'before.json').write_text(json.dumps({p.relative_to(root).as_posix():hashlib.sha256(p.read_bytes()).hexdigest() for p in files},indent=2),encoding='utf-8')
for p in (root/'Assets/Game/Module/WindwardFlow').rglob('*.cs'):
    dest=backup/'before'/p.relative_to(root);dest.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,dest)
shutil.copy2(root/'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomBoard.uss',backup/'WindwardRoomBoard.uss')
shutil.copytree(root/'Assets/GameResource/Resources/UI/Common/Fonts',backup/'fonts')
shutil.copy2(root/'ProjectSettings/ProjectSettings.asset',backup/'ProjectSettings.asset')
(backup/'git-status.txt').write_bytes(subprocess.check_output(['git','status','--porcelain=v1'],cwd=root))
print(json.dumps(dict(protected=len(files),backup=str(backup))))
