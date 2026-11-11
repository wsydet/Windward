"""Read-only final protection check. Never restores unrelated changes."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

from pathlib import Path
import json,hashlib
root=Path(__file__).resolve().parents[1]
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
digest=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
e=root/'docs/implementation/evidence/stage2-forest-crown-20261030'
prior=read(root/'.utmp/stage2-forest-crown-20261030/before.json')
baseline=prior
outside=read(root/'.utmp/stage2-forest-west-20261030/external-baseline.json')
allowed={'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestWestAcceptance.cs','Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardForestWestCases.cs',
 'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomBoard.cs',
 'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomBoard.uss',
 'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardRoomGraphWindow.cs',
 'docs/design/editor/windward-room-graph-and-trials.md','docs/design/editor/windward-level-authoring-adaptation.md',
 'docs/design/planning/decisions.md','docs/implementation/stage2-0243-acceptance-20261028.md','docs/design/implementation/README.md'}
changed=[p for p,h in baseline.items() if not (root/p).exists() or digest(root/p)!=h]
fonts=[p for p in baseline if p.startswith('Assets/GameResource/Resources/UI/Common/Fonts/')]
data=dict(protectedExistingFiles=len(baseline),changes=changed,unexpectedChanges=[p for p in changed if p not in allowed],
 oldWestAndEvidenceFiles=len(prior),oldWestAndEvidenceChanges=[p for p,h in prior.items() if ("/ForestWest" in p or "/evidence/" in p) and (not (root/p).exists() or digest(root/p)!=h)],
 oldCandidateAndEvidenceChanges=[p for p in changed if '/evidence/' in p or 'Assets/Game/Development/Windward/LevelAuthoring/' in p],
 projectFontFiles=len(fonts),projectFontChanges=[p for p in fonts if digest(root/p)!=baseline[p]],
 packageFontFiles=len(outside['packageFonts']),packageFontChanges=[p for p,h in outside['packageFonts'].items() if digest(Path(p))!=h],
 realStoreUnchanged={str(p):digest(p) for p in Path(outside['realStoreRoot']).rglob('*') if p.is_file()}==outside['realStore'],
 projectSettingsRestored=digest(root/'ProjectSettings/ProjectSettings.asset')==baseline['ProjectSettings/ProjectSettings.asset'])
target=e/'protection-final.json'
if target.exists():raise RuntimeError('Keep the existing receipt; use a fresh revision for another check.')
target.write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(data,ensure_ascii=False))
