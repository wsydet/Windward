"""Verify the new scenes retain every source object except the declared generated aperture."""

if __name__ == "__main__":
    raise SystemExit("Historical map inputs were archived by the approved 2026-11-10 cleanup. See docs/implementation/level-cleanup-execution-20261110/README.md; restore the matching backup before historical reproduction.")

import difflib
import json
import re
from pathlib import Path

root = Path(__file__).resolve().parents[1]
source = root / 'Assets/Game/Development/Windward/LevelAuthoring/ForestCrown20261030'
target = root / 'Assets/Game/Development/Windward/LevelAuthoring/ForestCrownOpenings20261030'

def documents(path):
    text = path.read_text(encoding='utf-8-sig')
    headers = list(re.finditer(r'^--- !u!(\d+) &(-?\d+)[^\n]*\n', text, re.M))
    return {h[2]: (h[1], text[h.start():headers[i+1].start() if i+1<len(headers) else len(text)])
            for i, h in enumerate(headers)}

rows = []
for name, old_key, new_key, side in [('WindAboveMantis', 'Right/1', 'opening-east-passage', 3),
                                      ('EndOfForest', 'Left/2', 'opening-west-passage', 2)]:
    before = documents(source / (name + '_Content.unity'))
    after = documents(target / (name + '_Content.unity'))
    assert before.keys() == after.keys(), 'Object added/removed'
    equal = 0
    allowed = []
    unexpected = []
    for key, (kind, text) in before.items():
        current = after[key][1]
        if text == current:
            equal += 1
            continue
        expected = text
        if key == '2009871441':
            expected = text.replace('__RoomPortal_' + old_key.replace('/', '_'), '__RoomOpening_' + new_key)
        elif key == '2009871442':
            expected = text.replace('  portKey: ' + old_key + '\n', '  portKey: ' + new_key + '\n')
            expected = expected.replace('anchor: {x: 283, y: 177.75}', 'anchor: {x: 283, y: 183.75}')
            expected += '  constrainAperture: 1\n  apertureMin: 176.75\n  apertureMax: 190.75\n'
        elif key == '2009871443':
            expected = text.replace('  m_Size: {x: 1, y: 3}', '  m_Size: {x: 1, y: 14}')
        elif key == '2009871444':
            expected = text.replace('m_LocalPosition: {x: 283, y: 177.75, z: 0}', 'm_LocalPosition: {x: 283, y: 183.75, z: 0}')
        elif name == 'WindAboveMantis' and key == '1530061084':
            expected += '  constrainAperture: 0\n  apertureMin: 0\n  apertureMax: 0\n'
        if expected == current:
            allowed.append(dict(id=key, kind=kind, change='Declared generated portal/shape only; legacy default fields inert'))
        else:
            unexpected.append(dict(id=key, diff=''.join(difflib.unified_diff(text.splitlines(True), current.splitlines(True)))[:3000]))
    rows.append(dict(room=name, totalDocuments=len(before), identical=equal, declared=allowed, unexpected=unexpected))

receipt = root / 'docs/implementation/evidence/stage2-forest-openings-20261030/content-source-proof-r1.json'
assert not receipt.exists(), 'Keep the previous receipt'
receipt.write_text(json.dumps(dict(scope='Full YAML document comparison against frozen Crown source; source maps, physics, hazards, checkpoints, mechanisms and camera unchanged', rows=rows), ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps([dict(room=r['room'], identical=r['identical'], declared=len(r['declared']), unexpected=len(r['unexpected'])) for r in rows], ensure_ascii=False))
assert not any(r['unexpected'] for r in rows)
