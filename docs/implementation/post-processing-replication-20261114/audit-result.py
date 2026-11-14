"""Narrow static protection / serialized baseline audit. Does not start Unity or modify assets."""
import hashlib
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
OUT = Path(__file__).resolve().parent
design = ROOT / 'docs/design/planning/post-processing-replication-20261114'
evidence = json.loads((design / 'evidence.json').read_text(encoding='utf-8-sig'))
sha = lambda p: hashlib.sha256(p.read_bytes()).hexdigest()
def components(path):
    result = {}
    for block in re.split(r'(?=^--- !u!)', path.read_text(encoding='utf-8-sig'), flags=re.M):
        name = re.search(r'^  m_Name: (.+)$', block, re.M)
        if not name or '\n  active:' not in block:
            continue
        result[name[1]] = {
            'active': re.search(r'^  active: (\d+)', block, re.M)[1] == '1',
            'parameters': {m[1]: {'override': m[2] == '1', 'serializedValue': m[3]} for m in re.finditer(
                r'^  (\w+):\n    m_OverrideState: (\d+)\n    m_Value: (.*)$', block, re.M)}}
    return result

profiles = {}
differences = []
for chapter, index in [('Prologue', 0), ('Forest', 1), ('Summit', 3)]:
    path = ROOT / f'Assets/GameResource/Windward/Rendering/PostProcessing/{chapter}PostProcess.asset'
    profiles[chapter] = {'path': str(path.relative_to(ROOT)), 'sha256': sha(path), 'components': components(path)}
    original = evidence['profiles'][index]['components']
    current = profiles[chapter]['components']
    for component, data in original.items():
        for key, value in data['parameters'].items():
            actual = current[component]['parameters'].get(key)
            if actual != value:
                differences.append({'chapter': chapter, 'component': component, 'parameter': key, 'source': value, 'current': actual})
    assert current['Tonemapping']['parameters']['mode']['serializedValue'] == ('0' if chapter == 'Prologue' else '1')
    assert current['ChromaticAberration']['parameters']['intensity']['serializedValue'] == ('0.05' if chapter == 'Prologue' else '0.03' if chapter == 'Forest' else '0')
    assert all(c['active'] and all(p['override'] for p in c['parameters'].values()) for c in current.values())

protected = []
for record in evidence['sources']:
    if record['path'].endswith(('PrologueHost.unity', 'ForestHost.unity', 'SummitHost.unity')):
        continue
    actual = sha(Path(record['path']))
    protected.append({'path': record['path'], 'expected': record['sha256'], 'actual': actual, 'unchanged': actual == record['sha256']})
assert all(r['unchanged'] for r in protected)
host = {}
script_meta = (ROOT / 'Assets/Game/Module/WindwardFlow/WindwardPostProcessingParticipant.cs.meta').read_text()
guid = re.search(r'guid: (\w+)', script_meta)[1]
for chapter in profiles:
    path = ROOT / f'Assets/Game/Levels/Windward/{chapter}/{chapter}Host.unity'
    text = path.read_text(encoding='utf-8-sig')
    host[chapter] = {'path': str(path.relative_to(ROOT)), 'sha256': sha(path), 'participantCount': text.count('guid: ' + guid)}
    assert host[chapter]['participantCount'] == 1
result = {'profiles': profiles, 'sourceParameterDifferences': differences, 'protectedSources': protected, 'hosts': host}
(OUT / 'asset-audit.json').write_text(json.dumps(result, indent=2), encoding='utf-8')
print(json.dumps({'protectedSourceCount': len(protected), 'allUnchanged': True, 'sourceParameterDifferences': differences, 'hosts': host}, indent=2))
