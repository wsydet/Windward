"""Verify the current dirty workspace and twelve-room evidence without restoring it."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

import hashlib,json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
e=root/'docs/implementation/evidence/stage2-forest-junction-20261029'
backup=root/'.utmp/stage2-forest-junction-20261029'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
digest=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
baseline=read(backup/'before.json')
external=backup/'external-baseline.json'
if not external.exists():
    fonts=read(root/'docs/implementation/evidence/stage2-0243-followup-20261028/font-bytes-before.json')
    store=read(root/'docs/implementation/evidence/stage2-0243-followup-20261028/real-store-check.json')
    external.write_text(json.dumps(dict(scope='Current-turn external baseline before any Junction Play/build; only Edit asset work has occurred',
        packageFonts={f['path']:digest(Path(f['path'])) for f in fonts},realStoreRoot=store['root'],
        realStore={str(p):digest(p) for p in Path(store['root']).rglob('*') if p.is_file()}),ensure_ascii=False,indent=2),encoding='utf-8')
outside=read(external)
expected={'docs/implementation/stage2-0243-acceptance-20261028.md','docs/design/implementation/README.md'}
changes=[dict(path=p,before=h,after=digest(root/p) if (root/p).exists() else None) for p,h in baseline.items() if not (root/p).exists() or digest(root/p)!=h]
project_fonts=[p for p in baseline if p.startswith('Assets/GameResource/Resources/UI/Common/Fonts/')]
data=dict(protected=len(baseline),unchanged=len(baseline)-len(changes),changes=changes,unexpected=[c for c in changes if c['path'] not in expected],
    previousCandidateOrEvidenceChanges=[c['path'] for c in changes if '/evidence/' in c['path'] or 'Assets/Game/Development/Windward/LevelAuthoring/' in c['path']],
    projectFontFiles=len(project_fonts),projectFontChanges=[p for p in project_fonts if digest(root/p)!=baseline[p]],
    packageFontFiles=len(outside['packageFonts']),packageFontChanges=[p for p,h in outside['packageFonts'].items() if digest(Path(p))!=h],
    realStoreUnchanged={str(p):digest(p) for p in Path(outside['realStoreRoot']).rglob('*') if p.is_file()}==outside['realStore'])
(e/'protection-candidate.json').write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps({k:v for k,v in data.items() if k!='changes'},ensure_ascii=False))
