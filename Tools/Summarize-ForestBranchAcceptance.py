"""Select explicit successful receipts; retain every earlier failure beside them."""
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
out = root / 'docs/implementation/evidence/stage2-forest-branch-20261029'
read = lambda p: json.loads(p.read_text(encoding='utf-8-sig'))
names = [p + '_Single_' + s for p in ['FirstStep', 'BrokenRoad', 'BrokenRoad_Top', 'JumpMushroom', 'JumpMushroom_Bottom', 'MushroomForest'] for s in ['Locked', 'Ready', 'Spent']]
names += ['F-B', 'B-J', 'J-M', 'J-Death', 'M-Death', 'CP-J-1', 'CP-J-2', 'CP-J-3', 'CP-M-1', 'CP-M-2', 'J-Launch', 'M-Follow', 'Pickup-10', 'Pickup-5', 'Cancel']
selected, failures, missing = [], [], []
for name in names:
    candidates = sorted(out.glob('editor-*/' + name + '.json'), key=lambda p: p.stat().st_mtime)
    good = []
    for path in candidates:
        data = read(path)
        cleanup = path.with_name(name + '-cleanup.json')
        clean = cleanup.exists() and not any(read(cleanup).get(k) for k in ['play', 'trial', 'cleaning'])
        passed = data.get('passed') is True or name == 'Cancel' and data.get('cancelBeforeReady') is True
        if passed and clean:
            good.append((path, data))
        elif not passed:
            failures.append({'name': name, 'file': path.relative_to(root).as_posix(), 'failure': data.get('failure')})
    if not good:
        missing.append(name)
        continue
    path, data = good[-1]
    frames = data.get('frames', [])
    selected.append({'name': name, 'file': path.relative_to(root).as_posix(), 'samples': len(frames),
                     **{k: data.get(k) for k in ['crossings', 'loads', 'unloads', 'recoveries', 'generated', 'launches', 'cameraSpan', 'cameraMismatchSamples', 'maxPlayers', 'duplicateRejected']},
                     'musicStarts': sorted({x['MusicStarts'] for x in frames}),
                     'runIds': sorted({x['run'] for x in frames}),
                     'playerIds': sorted({x['player'] for x in frames})})
summary = dict(expectedCases=len(names), passedCases=len(selected), missing=missing, selected=selected,
               samples=sum(row['samples'] for row in selected),
               cameraMismatchSamples=sum(row['cameraMismatchSamples'] or 0 for row in selected),
               maxPlayers=max((row['maxPlayers'] or 0 for row in selected), default=0),
               earlierFailures=failures,
               limitations=['Selected four candidates only; no other forest or summit coverage.',
                            'Local original mushroom/sticker attempts are not full-room-route acceptance.',
                            'B-J climb repeatedly crosses the boundary before stabilizing; crossings retained.',
                            'Second-batch M-Follow receipt was overwritten by the next preflight failure; rerun selected.'])
(out / 'editor-summary.json').write_text(json.dumps(summary, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({k: v for k, v in summary.items() if k != 'selected'}, ensure_ascii=False, indent=2))
