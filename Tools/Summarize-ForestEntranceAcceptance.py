"""Explicit final receipts; never infer approval or overwrite failed attempts."""
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
evidence = root / 'docs/implementation/evidence/stage2-forest-entrance-20261028'
first = 'editor-047205f1823b439c8446f4b6a153b7fa'
second = 'editor-f21dcb5980114f959c2a92ff3cd8a557'
third = 'editor-c1b857b4a79040068f5962a00fba0605'
fourth = 'editor-59498fd3421b47b8b2c99b3a9c12fe1d'
selected = {name: first for name in ['FirstStep_Single_Locked', 'FirstStep_Single_Ready', 'FirstStep_Single_Spent', 'Pair']}
selected.update({name: second for name in ['BrokenRoad_Single_Locked', 'BrokenRoad_Single_Ready', 'BrokenRoad_Single_Spent', 'FirstStep-Death', 'BrokenRoad-Death', 'Platform-41', 'Pickup', 'Cancel']})
selected.update({name: third for name in ['FirstStep-Checkpoint', 'BrokenRoad-Checkpoint', 'Platform-35', 'Platform-48', 'BrokenRoad-Route']})
selected['FirstStep-Route'] = fourth
rows = []
for name, directory in selected.items():
    path = evidence / directory / (name + '.json')
    value = json.loads(path.read_text(encoding='utf-8-sig'))
    cleanup = json.loads(path.with_name(name + '-cleanup.json').read_text(encoding='utf-8-sig'))
    frames = value.get('frames', [])
    row = {key: value.get(key) for key in ['name', 'passed', 'failure', 'initialPlayer', 'initialRun', 'storage', 'generated', 'crossings', 'recoveries', 'loads', 'unloads', 'cameraMismatchSamples', 'maxPlayers', 'duplicateRejected']}
    row.update(name=name, evidence=path.relative_to(evidence).as_posix(), sampleCount=len(frames),
               playerIdentities=sorted({frame['player'] for frame in frames}), runIds=sorted({frame['run'] for frame in frames}),
               musicStarts=sorted({frame['MusicStarts'] for frame in frames}), final=frames[-1] if frames else None,
               clean=not cleanup['play'] and not cleanup['trial'] and not cleanup['cleaning'] and cleanup['LastError'] is None and all(not scene['isDirty'] for scene in cleanup['scenes']))
    if name == 'Cancel':
        row['passed'] = value['cancelBeforeReady'] and row['clean']
    if name.startswith('FirstStep_Single'):
        # Initial observer checked ground. Recheck the recorded final pose against the unchanged room boundary.
        row['insideSelectedRoomRechecked'] = -20 <= frames[-1]['x'] < 20 and -8.25 <= frames[-1]['y'] < 13.75
        row['passed'] = row['passed'] and row['insideSelectedRoomRechecked']
    rows.append(row)
result = dict(scope='Only the explicitly authorized forest entrance pair', cases=len(rows),
              allSelectedPassed=all(row['passed'] and row['clean'] for row in rows),
              totalSamples=sum(row['sampleCount'] for row in rows),
              cameraMismatchSamples=sum(row['cameraMismatchSamples'] or 0 for row in rows),
              maxPlayers=max(row['maxPlayers'] or 0 for row in rows),
              isolatedStorageRoots=len({row['storage'] for row in rows if row['storage']}),
              supersededGroundOnlyBrokenRoadReady=first + '/BrokenRoad_Single_Ready.json',
              limitations=['BrokenRoad Single includes required FirstStep dependency.',
                           'Pair keeps both nodes loaded; no third-node dynamic unload is claimed.',
                           'Platform samples can stop during later falling; full recovery is proved by separate Death cases.',
                           'Sticker pickup uses a local legal start; upper complete route is not proved.',
                           'No difficulty grades or X created.'], rows=rows)
(evidence / 'editor-summary.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({key: value for key, value in result.items() if key != 'rows'}, ensure_ascii=False))
