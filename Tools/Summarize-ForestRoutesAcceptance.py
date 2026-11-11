"""Select successful bounded receipts while retaining earlier failed attempts."""
import json
from pathlib import Path

root = Path(__file__).resolve().parents[1]
out = root / 'docs/implementation/evidence/stage2-forest-routes-20261029'
read = lambda path: json.loads(path.read_text(encoding='utf-8-sig'))
names = ['M-UpperChain', 'M-Lower86', 'J-Hazard180', 'M-Hazard526', 'J-Hazard519', 'M-Hazard187',
         'J-MainSingle', 'J-MainAdjacent', 'M-MainSingle']
selected, missing, failures = [], [], []
for name in names:
    good = []
    for path in sorted(out.glob('editor-*/' + name + '.json'), key=lambda p: p.stat().st_mtime):
        d = read(path)
        cleanup_path = path.with_name(name + '-cleanup.json')
        clean = False
        if cleanup_path.exists():
            c = read(cleanup_path)
            clean = not any(c.get(k) for k in ['play', 'trial', 'cleaning']) and not any(s['isDirty'] for s in c['scenes'])
        if d['passed'] and clean:
            good.append((path, d))
        elif not d['passed']:
            failures.append(dict(name=name, file=path.relative_to(root).as_posix(), failure=d['failure'], contacts=d.get('deathContacts')))
    if not good:
        missing.append(name)
        continue
    path, d = good[-1]
    frames = d['frames']
    selected.append(dict(name=name, file=path.relative_to(root).as_posix(), samples=len(frames),
                         **{k: d[k] for k in ['maxPlayers', 'cameraMismatch', 'recoveries', 'deathImpulses', 'launched', 'deathContacts', 'terminal']},
                         runs=sorted({r['run'] for r in frames}), players=sorted({r['player'] for r in frames}),
                         musicStarts=sorted({r['musicStarts'] for r in frames})))
result = dict(expected=len(names), passed=len(selected), missing=missing, selected=selected, failures=failures,
              samples=sum(r['samples'] for r in selected), cameraMismatch=sum(r['cameraMismatch'] for r in selected),
              maxPlayers=max((r['maxPlayers'] for r in selected), default=0),
              scope='Same four candidates only; newly authorized three complete main routes plus six local contact cases; no optional-branch or whole-chapter claim')
(out / 'summary.json').write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({k: v for k, v in result.items() if k not in ['selected', 'failures']}, ensure_ascii=False))
