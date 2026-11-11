"""Protect the current candidate before introducing opt-in perimeter ports."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

from pathlib import Path
import hashlib,json,shutil
root=Path(__file__).resolve().parents[1]
backup=root/'.utmp/stage2-room-sized-ports-20261030'
backup.mkdir(exist_ok=False,parents=True)
sources=[root/'Assets/Game/Development/Windward/LevelAuthoring/ForestWest20261030',root/'docs/implementation/evidence/stage2-forest-west-20261030']
files=[p for source in sources for p in source.rglob('*') if p.is_file()]
for name in ['WindwardRoomDefinition.cs','Editor/LevelAuthoring/WindwardRoomBoard.cs','Editor/LevelAuthoring/WindwardRoomGraphWindow.cs']:
    p=root/'Assets/Game/Module/WindwardFlow'/name
    target=backup/name;target.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,target)
(backup/'protected.json').write_text(json.dumps({p.relative_to(root).as_posix():hashlib.sha256(p.read_bytes()).hexdigest() for p in files},indent=2),encoding='utf-8')
print(json.dumps(dict(protected=len(files),backup=str(backup))))
