"""Hash comparison only. Never restores user files or treats test roots as real saves."""
import hashlib
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
out = root / 'docs/implementation/evidence/stage2-room-product-20261028'
def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))
def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()
baseline = read(root / '.utmp/stage2-room-product-20261028/protected-before.json')
changes = [dict(path=r['path'], before=r['sha256'], after=digest(root/r['path']) if (root/r['path']).exists() else None)
           for r in baseline if not (root/r['path']).exists() or digest(root/r['path']) != r['sha256']]
expected = {
    'Assets/Game/Module/Player/PlayerHitScene.cs',
    'Assets/Game/Module/Player/PlayerModule.cs',
    'Assets/Game/Module/Player/PlayerSessionContracts.cs',
    'Assets/Game/Module/WindwardFlow/WindwardLevel.cs',
    'Assets/Game/Module/WindwardFlow/WindwardRoomCameraTrigger.cs',
    'Assets/Game/Module/WindwardFlow/WindwardRoomPresentation.cs',
    'Assets/Game/Module/WindwardFlow/WindwardS8DeltaDriver.cs',
    'Assets/Game/Module/WindwardPlayer/WindwardFlagActor.cs',
    'Assets/Game/Module/WindwardFlow/Editor/LevelAuthoring/WindwardLevelAuthoringAdapter.cs',
    'docs/implementation/stage2-0243-acceptance-20261028.md',
    'docs/design/planning/decisions.md',
}
fonts = read(root / 'docs/implementation/evidence/stage2-0243-followup-20261028/font-bytes-before.json')
font_changes = [r['path'] for r in fonts if digest(Path(r['path'])) != r['sha256'].upper()]
store = read(root / 'docs/implementation/evidence/stage2-0243-followup-20261028/real-store-check.json')
actual_store = {str(p):digest(p) for p in Path(store['root']).rglob('*') if p.is_file()}
summary = dict(protected=len(baseline), unchanged=len(baseline)-len(changes), changes=changes,
               unexpected=[r for r in changes if r['path'] not in expected],
               packageFontFiles=len(fonts), packageFontChanges=font_changes,
               realStoreRoot=store['root'], realStoreUnchanged=actual_store==store['files'],
               realStoreFiles=actual_store, legacyPopulatedFixtureTested=False)
(out / 'protection-final.json').write_text(json.dumps(summary, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps(summary, ensure_ascii=False))
