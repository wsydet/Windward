"""Reuse source-fingerprint checks; config references use canonical identities, not instance IDs."""
from pathlib import Path
root=Path(__file__).resolve().parents[1]
tools=root/'Tools'
for old,new in [('Stage2-ForestHubContentProof.cs.txt','Stage2-ForestJunctionContentProof.cs.txt'),('Stage2-ForestHubReferenceProof.cs.txt','Stage2-ForestJunctionReferenceProof.cs.txt'),('Stage2-ForestHubOldContentProof.cs.txt','Stage2-ForestJunctionOldContentProof.cs.txt')]:
    dst=tools/new
    if dst.exists():raise RuntimeError('Preserve prepared proof '+new)
    s=(tools/old).read_text(encoding='utf-8-sig').replace('WindwardForestHubBuilder','WindwardForestJunctionBuilder')
    if 'ContentProof.cs' in new and 'OldContent' not in new:
        a=s.index('  var mushrooms=');b=s.index('\n',a)
        s=s[:a]+'  var mushrooms=actual.Values.SelectMany(r=>r.GetComponentsInChildren<Game.WindwardPlayer.WindwardMushroom>(true)).Select(m=>m.name).ToArray(); // All behavior fields/references are compared separately by canonical reference-proof.\n'+s[b+1:]
    if 'OldContent' in new:
        s=s.replace('WindwardForestForkBuilder','WindwardForestHubBuilder').replace('"LonelySticker","DandelionBounce"}','"LonelySticker","DandelionBounce","Rest","Crossroad"}').replace('old-ten-content-copy-proof','old-twelve-content-copy-proof')
    dst.write_text(s,encoding='utf-8')
print('Prepared three targeted proofs')
