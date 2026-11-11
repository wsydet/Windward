"""Snapshot the dirty workspace and clone only the accepted candidate into a new revision."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

from pathlib import Path
import hashlib,json,re,shutil,subprocess,uuid

root=Path(__file__).resolve().parents[1]
backup=root/'.utmp/stage2-connection-closure-20261031'
evidence=root/'docs/implementation/evidence/stage2-connection-closure-20261031'
if backup.exists() or evidence.exists():raise RuntimeError('Preserve existing closure request')
backup.mkdir(parents=True);evidence.mkdir(parents=True)
digest=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
files=[p for folder in ['Assets','Packages','ProjectSettings','docs'] for p in (root/folder).rglob('*') if p.is_file()]
files += [root/name for name in ['AGENTS.md','CLAUDE.md'] if (root/name).exists()]
before={p.relative_to(root).as_posix():digest(p) for p in files}
(backup/'before.json').write_text(json.dumps(before,ensure_ascii=False,indent=2),encoding='utf-8')
(backup/'git-status.txt').write_text(subprocess.check_output(['git','status','--short','-uall'],cwd=root).decode('utf-8',errors='replace'),encoding='utf-8')
for folder in ['Assets/Game/Module/WindwardFlow','Assets/GameResource/Resources/UI/Common/Fonts']:
    shutil.copytree(root/folder,backup/folder)
shutil.copy2(root/'ProjectSettings/ProjectSettings.asset',backup/'ProjectSettings.asset')
old='Assets/Game/Development/Windward/LevelAuthoring/AllThemes20261030'
new='Assets/Game/Development/Windward/LevelAuthoring/ConnectionClosure20261031'
if (root/new).exists():raise RuntimeError('Candidate already exists')
mapping={}
for meta in (root/old).rglob('*.meta'):
    match=re.search(r'^guid: ([0-9a-f]{32})',meta.read_text(encoding='utf-8-sig'),re.M)
    if not match:raise RuntimeError('Missing GUID '+str(meta))
    mapping[match[1]]=uuid.uuid4().hex
shutil.copytree(root/old,root/new)
changed=[]
for path in (root/new).rglob('*'):
    if not path.is_file():continue
    data=path.read_bytes()
    if path.suffix not in ['.meta','.asset','.unity','.mat','.json']:continue
    text=data.decode('utf-8-sig')
    text=text.replace(old,new).replace('windward-alltheme-','windward-closure-')
    text=re.sub(r'\b[0-9a-f]{32}\b',lambda m:mapping.get(m[0],m[0]),text)
    path.write_text(text,encoding='utf-8')
    changed.append(path.relative_to(root).as_posix())
receipt={'source':old,'target':new,'protectedFiles':len(before),'copiedFiles':sum(p.is_file() for p in (root/new).rglob('*')),'guidMap':mapping,'stableRoomIdsRetained':True,'levelPrefix':'windward-closure-','textFilesRemapped':changed,'scope':'Fresh candidate only; no tests/builds, no formal adoption; source hash checks follow Unity import'}
(evidence/'copy-request.json').write_text(json.dumps(receipt,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in receipt.items() if k not in ['guidMap','textFilesRemapped']},ensure_ascii=False))
