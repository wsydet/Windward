"""Compare this run's protected files; never restores or modifies source assets."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'docs/implementation/evidence/stage2-camera-rooms-20261028'


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def save(name, value):
    (OUT / name).write_text(json.dumps(value, ensure_ascii=False, indent=2)+'\n',encoding='utf-8')


baseline = read(ROOT / '.utmp/stage2-camera-rooms-20261028/protected-before.json')
differences = [dict(path=p, before=h, after=sha(ROOT/p) if (ROOT/p).exists() else None) for p,h in baseline.items() if not (ROOT/p).exists() or sha(ROOT/p)!=h]
current = {p.relative_to(ROOT).as_posix() for folder in ['Assets','ProjectSettings','Packages','.agents'] for p in (ROOT/folder).rglob('*') if p.is_file()}
new = sorted(current-set(baseline))
expected_prefix = 'Assets/Game/Development/Windward/LevelAuthoring/CameraRoomPreflight20261028'
save('protected-files-final.json',dict(beforeCount=len(baseline),unchanged=len(baseline)-len(differences),differences=differences,newFiles=new,unexpectedNewFiles=[p for p in new if not p.startswith(expected_prefix)]))

# Compare with the previously established migrated-font baseline, not an invented fresh baseline.
fonts = read(ROOT / 'docs/implementation/evidence/stage2-0243-followup-20261028/font-bytes-before.json')
font_diff=[dict(path=r['path'],expected=r['sha256'],actual=sha(Path(r['path']))) for r in fonts if sha(Path(r['path']))!=r['sha256']]
save('font-baseline-comparison.json',dict(baseline='stage2-0243-followup-20261028/font-bytes-before.json',files=len(fonts),differences=font_diff,scope='Post-run comparison with prior migrated baseline; not installation-time pristine bytes'))
store = read(ROOT / 'docs/implementation/evidence/stage2-0243-followup-20261028/real-store-check.json')
root = Path(store['root'])
actual = {str(p):sha(p).upper() for p in root.rglob('*') if p.is_file()}
save('real-store-comparison.json',dict(root=str(root),matchesPriorEmptyBaseline=actual==store['files'],files=actual,populatedLegacySaveFixture=False))
known_writable_fonts = {
    'Assets/GameResource/Resources/UI/Common/Fonts/DefaultLight/DefaultLightSans.asset',
    'Assets/GameResource/Resources/UI/Common/Fonts/EmberGenerated/a32ba8ab7d4aa814e8b5f0a267b29b42/DingTalk-JinBuTi SDF.asset',
}
assert not [d for d in differences if d['path'] not in known_writable_fonts], differences
assert not [p for p in new if not p.startswith(expected_prefix)], new
assert not font_diff, font_diff
assert actual==store['files'], actual
print(json.dumps(dict(protected=len(baseline),unchanged=len(baseline)-len(differences),projectWritableFontByteChanges=len(differences),newFiles=len(new),packageFontFiles=len(fonts),packageFontDifferences=len(font_diff),realStoreMatches=True)))
