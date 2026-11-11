"""Restore only verified build side effects from this turn's exact dirty-workspace backup."""
import hashlib,json,shutil,sys
from pathlib import Path
root=Path(__file__).resolve().parents[1]
backup=root/'.utmp/stage2-forest-openings-20261030'
revision=sys.argv[1] if len(sys.argv)>1 else 'R1'
if revision != 'R1':raise ValueError('Select explicit West build revision')
generated=root/'.utmp/stage2-forest-openings-20261030/build-generated'
if generated.exists():raise RuntimeError('Preserve prior generated snapshots')
baseline=json.loads((backup/'before.json').read_text(encoding='utf-8-sig'))
fonts=root/'Assets/GameResource/Resources/UI/Common/Fonts'
digest=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
changed=[p for p in fonts.rglob('*') if p.is_file() and digest(p)!=baseline[p.relative_to(root).as_posix()]]
if not {p.name for p in changed}<={'DefaultLightSans.asset','DingTalk-JinBuTi SDF.asset'}:raise RuntimeError('Unexpected font mutation set')
settings=root/'ProjectSettings/ProjectSettings.asset'
before=(backup/'ProjectSettings.asset').read_text(encoding='utf-8')
after=settings.read_text(encoding='utf-8')
known='  preloadedAssets:\n  - {fileID: -944628639613478452, guid: 052faaac586de48259a63d0c4782560b, type: 3}\n'
if after.replace(known,'  preloadedAssets: []\n')!=before:raise RuntimeError('Other ProjectSettings changes present')
rows=[]
for p in changed+([settings] if digest(settings)!=baseline['ProjectSettings/ProjectSettings.asset'] else []):
    rel=p.relative_to(root);dst=generated/rel;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,dst)
    original=backup/'ProjectSettings.asset' if p==settings else backup/'fonts'/p.relative_to(fonts)
    if digest(original)!=baseline[rel.as_posix()]:raise RuntimeError('Backup mismatch')
    shutil.copy2(original,p);rows.append(dict(path=rel.as_posix(),restored=digest(p)==baseline[rel.as_posix()]))
receipt='build-side-effects-restored.json' if revision=='R1' else 'build-r2-side-effects-restored.json'
(root/'docs/implementation/evidence/stage2-forest-openings-20261030'/receipt).write_text(json.dumps(rows,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(rows,ensure_ascii=False))
