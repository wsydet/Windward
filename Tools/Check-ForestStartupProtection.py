"""Protect the dirty baseline for the startup/main-route follow-up only."""
import hashlib,json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
digest=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
baseline=read(root/'.utmp/stage2-forest-startup-20261029/before.json')
expected={
 'Assets/Game/Module/Entity/CollapsingPlatform2D.cs',
 'Assets/Game/Module/WindwardFlow/WindwardFlowModule.cs',
 'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardLevelAuthoringAdapter.cs',
 'docs/implementation/stage2-0243-acceptance-20261028.md',
 'docs/design/implementation/README.md',
}
changes=[dict(path=p,before=h,after=digest(root/p) if (root/p).exists() else None)
 for p,h in baseline.items() if not (root/p).exists() or digest(root/p)!=h]
fonts=read(root/'docs/implementation/evidence/stage2-0243-followup-20261028/font-bytes-before.json')
store=read(root/'docs/implementation/evidence/stage2-0243-followup-20261028/real-store-check.json')
actual={str(p):digest(p).upper() for p in Path(store['root']).rglob('*') if p.is_file()}
data=dict(protected=len(baseline),unchanged=len(baseline)-len(changes),changes=changes,
 unexpected=[c for c in changes if c['path'] not in expected],
 packageFontFiles=len(fonts),packageFontChanges=[f['path'] for f in fonts if digest(Path(f['path']))!=f['sha256'].lower()],
 realStoreUnchanged=actual=={p:h.upper() for p,h in store['files'].items()},
 previousCandidateAndEvidenceChanges=[c['path'] for c in changes if '/evidence/' in c['path'] or '/LevelAuthoring/' in c['path'] and not c['path'].endswith('.cs')])
out=root/'docs/implementation/evidence/stage2-forest-startup-20261029/protection-final.json'
out.write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(data,ensure_ascii=False))
