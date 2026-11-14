"""Read-only Mountain audit and narrowly scoped lens-dirt copy for this implementation."""
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
OUT = Path(__file__).resolve().parent
design = ROOT / 'docs/design/planning/post-processing-replication-20261114'
evidence = json.loads((design / 'evidence.json').read_text(encoding='utf-8-sig'))
sha = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()
records = evidence['sources'] + [{'path': p['path'], 'sha256': p['sha256']} for p in evidence['profiles']]
audit = [{'path': r['path'], 'expected': r['sha256'], 'actual': sha(Path(r['path']))} for r in records]
(OUT / 'source-recheck.json').write_text(json.dumps(audit, indent=2), encoding='utf-8')
changed = [r for r in audit if r['actual'] != r['expected']]
print('Design-source hashes:', len(audit), 'changed:', len(changed))
if changed:
    print(json.dumps(changed, indent=2))
    raise SystemExit('Review source changes before copying.')

sources = [Path(evidence['oldRoot']) / f'Assets/render/lensDirt{i}.png' for i in (7, 8)]
sizes = {p.stat().st_size for p in sources}
candidates = [p for p in (ROOT / 'Assets').rglob('*') if p.is_file() and p.suffix.lower() in ('.png', '.jpg', '.tga', '.psd') and p.stat().st_size in sizes]
hashes = {sha(p): str(p.relative_to(ROOT)) for p in candidates}
copies = []
target = ROOT / 'Assets/GameResource/Windward/Rendering/PostProcessing/Textures'
target.mkdir(parents=True, exist_ok=True)
for source in sources:
    digest = sha(source)
    if digest in hashes:
        raise SystemExit('Existing identical texture: ' + hashes[digest])
    # Keep source GUID only after a full meta collision check. Import settings stay intact.
    meta = source.with_suffix('.png.meta').read_text(encoding='utf-8-sig')
    guid = next(line.split(':', 1)[1].strip() for line in meta.splitlines() if line.startswith('guid:'))
    collisions = [str(p) for p in (ROOT / 'Assets').rglob('*.meta') if ('guid: ' + guid) in p.read_text(encoding='utf-8-sig', errors='replace')]
    if collisions:
        raise SystemExit('GUID collision: ' + repr(collisions))
    destination = target / source.name
    if destination.exists():
        raise SystemExit('Destination already exists: ' + str(destination))
    destination.write_bytes(source.read_bytes())
    destination.with_suffix('.png.meta').write_bytes(source.with_suffix('.png.meta').read_bytes())
    copies.append({'source': str(source), 'destination': str(destination.relative_to(ROOT)), 'sha256': digest, 'guid': guid, 'identicalCandidatesChecked': len(candidates)})
(OUT / 'texture-copy.json').write_text(json.dumps(copies, indent=2), encoding='utf-8')
print('Copied two byte-identical textures and import settings; GUID collisions: 0.')
