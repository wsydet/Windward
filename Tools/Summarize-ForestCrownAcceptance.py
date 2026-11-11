"""Index scoped Crown receipts by completion time; never overwrite raw evidence."""
import json
import sys
from pathlib import Path

root = Path(__file__).resolve().parents[1]
evidence = root / 'docs/implementation/evidence/stage2-forest-crown-20261030'
read = lambda p: json.loads(p.read_text(encoding='utf-8-sig'))
rows = []
for path in evidence.glob('editor-*/*.json'):
    data = read(path)
    if 'passed' in data and 'name' in data and 'terminal' in data:
        rows.append((path, data))
latest = {}
for path, data in sorted(rows, key=lambda row: row[0].stat().st_mtime_ns):
    latest[data['name']] = (path, data)
selected = []
for name, (path, data) in sorted(latest.items()):
    cleanup = path.with_name(path.stem + '-cleanup.json')
    clean = read(cleanup) if cleanup.exists() else None
    selected.append(dict(case=name, receipt=path.relative_to(root).as_posix(),
                         passed=data['passed'], failure=data['failure'],
                         maxPlayers=data['maxPlayers'], cameraMismatch=data['cameraMismatch'],
                         deathImpulses=data['deathImpulses'], recoveries=data['recoveries'],
                         clean=clean is not None and not any(clean[k] for k in ['play', 'trial', 'cleaning'])
                         and not any(s['isDirty'] for s in clean['scenes'])))
target = evidence / (sys.argv[1] if len(sys.argv)>1 else 'editor-selected-final.json')
if target.exists():
    raise RuntimeError('Preserve prior index; choose a new explicit revision.')
result = dict(scope='Crown only; incremental receipts across documented candidate/input revisions; raw failures retained',
              count=len(selected), passed=sum(r['passed'] for r in selected),
              allClean=all(r['clean'] for r in selected), rawResults=len(rows),
              rawFailures=sum(not d['passed'] for _, d in rows), rows=selected)
target.write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({k: v for k, v in result.items() if k != 'rows'}, ensure_ascii=False))
